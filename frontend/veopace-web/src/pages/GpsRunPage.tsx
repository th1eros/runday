import React, { useCallback, useEffect, useRef, useState } from 'react';
import { useLocation, useNavigate } from 'react-router-dom';
import * as L from 'leaflet';
import 'leaflet/dist/leaflet.css';
import { workoutService, type GpsCoordinate } from '../services/workoutService';

interface RouteState {
  workout: { id: string; name: string; plannedDistanceKm: number };
}

type Status = 'idle' | 'running' | 'paused' | 'saving' | 'saved';

const MAX_POINTS = 5000;
const MAX_ACCURACY = 50;
const MAX_SPEED = 12;

const distanceBetween = (a: GpsCoordinate, b: GpsCoordinate) => {
  const rad = (value: number) => value * Math.PI / 180;
  const lat = rad(b.latitude - a.latitude);
  const lon = rad(b.longitude - a.longitude);
  const x = Math.sin(lat / 2) ** 2 +
    Math.cos(rad(a.latitude)) * Math.cos(rad(b.latitude)) *
    Math.sin(lon / 2) ** 2;
  return 12742000 * Math.atan2(Math.sqrt(x), Math.sqrt(1 - x));
};

const formatTime = (seconds: number) =>
  [Math.floor(seconds / 3600), Math.floor(seconds / 60) % 60, seconds % 60]
    .map(value => String(value).padStart(2, '0')).join(':');

const formatPace = (km: number, seconds: number) => {
  if (km <= 0 || seconds <= 0) return '--:--';
  const pace = Math.round(seconds / km);
  return `${String(Math.floor(pace / 60)).padStart(2, '0')}:${String(pace % 60).padStart(2, '0')}`;
};

export const GpsRunPage: React.FC = () => {
  const navigate = useNavigate();
  const location = useLocation();
  const workout = (location.state as RouteState | null)?.workout;

  const mapElement = useRef<HTMLDivElement>(null);
  const map = useRef<L.Map | null>(null);
  const line = useRef<L.Polyline | null>(null);
  const watch = useRef<number | null>(null);
  const points = useRef<GpsCoordinate[]>([]);
  const startedAt = useRef<number | null>(null);
  const elapsedBeforePause = useRef(0);
  const lastTimestamp = useRef(0);

  const [status, setStatus] = useState<Status>('idle');
  const [coordinates, setCoordinates] = useState<GpsCoordinate[]>([]);
  const [distanceKm, setDistanceKm] = useState(0);
  const [elapsed, setElapsed] = useState(0);
  const [accuracy, setAccuracy] = useState<number | null>(null);
  const [error, setError] = useState('');

  const stopGps = useCallback(() => {
    if (watch.current !== null) navigator.geolocation.clearWatch(watch.current);
    watch.current = null;
  }, []);

  const pause = useCallback(() => {
    stopGps();
    if (startedAt.current !== null) {
      elapsedBeforePause.current += Date.now() - startedAt.current;
      startedAt.current = null;
    }
    setStatus('paused');
  }, [stopGps]);

  const onPosition = useCallback((position: GeolocationPosition) => {
    const { latitude, longitude, accuracy: gpsAccuracy } = position.coords;
    setAccuracy(gpsAccuracy);

    if (!Number.isFinite(gpsAccuracy) || gpsAccuracy > MAX_ACCURACY ||
        !Number.isFinite(latitude) || !Number.isFinite(longitude) ||
        Math.abs(latitude) > 90 || Math.abs(longitude) > 180) return;

    const timestamp = Math.max(position.timestamp, lastTimestamp.current + 1);
    const point: GpsCoordinate = {
      latitude,
      longitude,
      accuracyMeters: gpsAccuracy,
      recordedAtUtc: new Date(timestamp).toISOString()
    };

    const previous = points.current;

    if (previous.length >= MAX_POINTS) {
      pause();
      setError('Limite de pontos GPS atingido. Finalize a corrida.');
      return;
    }

    if (previous.length) {
      const last = previous[previous.length - 1];
      const segment = distanceBetween(last, point);
      const time = timestamp - new Date(last.recordedAtUtc).getTime();

      if (time <= 0 || segment / (time / 1000) > MAX_SPEED || segment < 3) return;
      setDistanceKm(value => value + segment / 1000);
    }

    lastTimestamp.current = timestamp;
    points.current = [...previous, point];
    setCoordinates(points.current);
  }, [pause]);

  const start = useCallback(() => {
    if (!navigator.geolocation) {
      setError('GPS não disponível neste navegador.');
      return;
    }

    setError('');
    startedAt.current = Date.now();
    stopGps();

    watch.current = navigator.geolocation.watchPosition(
      onPosition,
      gpsError => {
        pause();
        setError(gpsError.code === 1
          ? 'Permissão de localização negada.'
          : 'Falha ao obter localização GPS. Tente novamente.');
      },
      { enableHighAccuracy: true, maximumAge: 0, timeout: 15000 }
    );

    setStatus('running');
  }, [onPosition, pause, stopGps]);

  const finish = async () => {
    if (!workout || status === 'saving') return;

    pause();

    const seconds = Math.floor(elapsedBeforePause.current / 1000);
    const km = distanceKm;

    if (points.current.length < 2 || km <= 0 || seconds <= 0) {
      setError('São necessários dois pontos GPS válidos e tempo de corrida maior que zero.');
      return;
    }

    setStatus('saving');
    setError('');

    try {
      await workoutService.createExecution(workout.id, {
        executedDistanceKm: Number(km.toFixed(3)),
        executedDuration: formatTime(seconds),
        executedPace: formatPace(km, seconds),
        avgHeartRate: null,
        executionNotes: 'Execução registrada por GPS.',
        isCooperTest: false,
        gpsCoordinates: points.current
      });
      setStatus('saved');
    } catch {
      setStatus('paused');
      setError('Falha ao salvar. Os pontos permanecem nesta tela. Tente novamente.');
    }
  };

  useEffect(() => {
    if (!mapElement.current || map.current) return;

    const instance = L.map(mapElement.current, { zoomControl: false })
      .setView([-14.235, -51.9253], 4);

    L.tileLayer('https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png', {
      attribution: '&copy; OpenStreetMap contributors',
      maxZoom: 19
    }).addTo(instance);

    L.control.zoom({ position: 'bottomright' }).addTo(instance);
    line.current = L.polyline([], { color: '#b65c83', weight: 5 }).addTo(instance);
    map.current = instance;

    return () => {
      instance.remove();
      map.current = null;
      line.current = null;
    };
  }, []);

  useEffect(() => {
    if (!map.current || !line.current || !coordinates.length) return;
    const route = coordinates.map(p => [p.latitude, p.longitude] as L.LatLngTuple);
    line.current.setLatLngs(route);
    map.current.setView(route[route.length - 1], 17);
  }, [coordinates]);

  useEffect(() => {
    if (status !== 'running') return;
    const timer = window.setInterval(() => {
      setElapsed(Math.floor(
        (elapsedBeforePause.current +
          (startedAt.current ? Date.now() - startedAt.current : 0)) / 1000
      ));
    }, 1000);
    return () => window.clearInterval(timer);
  }, [status]);

  useEffect(() => () => {
    stopGps();
    startedAt.current = null;
  }, [stopGps]);

  if (!workout) {
    return (
      <section className="mx-auto max-w-lg rounded-2xl border bg-white p-6 text-center space-y-4">
        <h1 className="text-xl font-semibold">Nenhum treino selecionado</h1>
        <button onClick={() => navigate('/workouts')} className="btn-primary w-full">
          Voltar aos treinos
        </button>
      </section>
    );
  }

  return (
    <main className="mx-auto max-w-xl space-y-4 pb-6">
      <header className="flex justify-between items-center">
        <button onClick={() => navigate('/workouts')} disabled={status === 'running' || status === 'saving'} className="btn-secondary">
          Voltar
        </button>
        <span className="technical-label">CORRIDA GPS</span>
      </header>

      <section className="surface p-5 space-y-1">
        <p className="technical-label">TREINO SELECIONADO</p>
        <h1 className="text-xl font-semibold">{workout.name}</h1>
        <p className="text-sm">Meta: {workout.plannedDistanceKm.toFixed(2)} km</p>
      </section>

      <section className="grid grid-cols-2 gap-3">
        <div className="col-span-2 rounded-2xl bg-stone-900 p-6 text-center text-white">
          <p className="text-xs text-stone-400">TEMPO DECORRIDO</p>
          <p className="mt-2 font-mono text-5xl tabular-nums">{formatTime(elapsed)}</p>
        </div>
        <div className="surface p-4">
          <p className="text-xs">DISTÂNCIA</p>
          <p className="text-3xl font-semibold tabular-nums">{distanceKm.toFixed(2)}</p>
          <p className="text-xs">quilômetros</p>
        </div>
        <div className="surface p-4">
          <p className="text-xs">RITMO MÉDIO</p>
          <p className="text-3xl font-semibold tabular-nums">{formatPace(distanceKm, elapsed)}</p>
          <p className="text-xs">min/km</p>
        </div>
      </section>

      <section className="surface overflow-hidden">
        <div className="flex justify-between p-4">
          <h2 className="text-sm font-semibold">Percurso GPS</h2>
          <span className="text-xs">
            {accuracy === null ? 'Aguardando GPS' : `Precisão: ${Math.round(accuracy)} m`}
          </span>
        </div>
        <div ref={mapElement} className="h-72 w-full bg-stone-100" />
      </section>

      {error && <p role="alert" className="rounded-xl bg-rose-50 border border-rose-200 p-4 text-sm text-rose-800">{error}</p>}

      {status === 'saved' ? (
        <section className="rounded-2xl bg-emerald-50 border border-emerald-200 p-5 text-center space-y-3">
          <h2 className="font-semibold text-emerald-900">Corrida salva</h2>
          <button onClick={() => navigate('/workouts')} className="btn-primary w-full">
            Voltar aos treinos
          </button>
        </section>
      ) : (
        <section className="grid grid-cols-2 gap-3">
          {status === 'idle' ? (
            <button onClick={start} className="btn-primary col-span-2 min-h-14">Iniciar corrida</button>
          ) : status === 'running' ? (
            <>
              <button onClick={pause} className="btn-secondary min-h-14">Pausar</button>
              <button onClick={() => void finish()} className="btn-primary min-h-14">Finalizar</button>
            </>
          ) : status === 'paused' ? (
            <>
              <button onClick={start} className="btn-secondary min-h-14">Retomar</button>
              <button onClick={() => void finish()} className="btn-primary min-h-14">Finalizar</button>
            </>
          ) : (
            <p className="col-span-2 text-center p-4">Salvando execução...</p>
          )}
        </section>
      )}

      <p className="text-center text-xs text-stone-400">
        Mantenha esta tela aberta durante a corrida. O GPS depende da permissão de localização do dispositivo.
      </p>
    </main>
  );
};