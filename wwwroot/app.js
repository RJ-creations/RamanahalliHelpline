import { initializeApp } from 'https://www.gstatic.com/firebasejs/10.14.0/firebase-app.js';
import { getMessaging, getToken, onMessage } from 'https://www.gstatic.com/firebasejs/10.14.0/firebase-messaging.js';

const firebaseConfig = {
  "apiKey": "AIzaSyCG3HaEVpIBBknlDnf7U1yGzQ9U3NlhjGA",
  "authDomain": "ramanahallihelpline.firebaseapp.com",
  "projectId": "ramanahallihelpline",
  "storageBucket": "ramanahallihelpline.firebasestorage.app",
  "messagingSenderId": "639001526681",
  "appId": "1:639001526681:web:102008eff38c9edd8ed308"
};
const VAPID_PUBLIC_KEY = "BCgWKwzkWJADVvVx4DhLHcR7UNtGf-ZAG9qhCFQAvsB7At50SRF8XBD7nOSjAHrMjgEcBHiKBhyb9BpVPYdrOLQ";

const app = initializeApp(firebaseConfig);
const messaging = getMessaging(app);

async function registerServiceWorker() {
  if ('serviceWorker' in navigator) {
    const reg = await navigator.serviceWorker.register('/firebase-messaging-sw.js');
    console.log('SW registered', reg.scope);
    return reg;
  }
  throw new Error('No service worker support');
}

async function registerFCM() {
  try {
    await Notification.requestPermission();
    const reg = await registerServiceWorker();
    const token = await getToken(messaging, { vapidKey: VAPID_PUBLIC_KEY });
    console.log('FCM token', token);
    if (token) {
      await fetch('/api/tokens/register', { method: 'POST', headers: { 'Content-Type': 'application/json' }, body: JSON.stringify({ token, name: 'Unknown' }) });
    }
  } catch(e) { console.error('FCM register failed', e); }
}

document.getElementById('enable').addEventListener('click', async ()=>{
  await registerFCM();
  document.getElementById('enable').textContent = 'Enabled';
  document.getElementById('enable').disabled = true;
});

onMessage(messaging, payload => {
  try { const m = document.getElementById('sirenMedium'); m.currentTime = 0; m.play().catch(()=>{}); setTimeout(()=>m.pause(),12000); } catch(e){}
  if (navigator.vibrate) navigator.vibrate([300,150,300]);
  const list = document.getElementById('alertsList');
  if (list) { const el = document.createElement('div'); el.className='p-2 mb-2 bg-gray-100'; el.innerHTML = `<strong>${payload?.data?.raisedBy||'Alert'}</strong><div>${payload?.notification?.body||''}</div>`; list.prepend(el); }
});

document.getElementById('helpBtn').addEventListener('click', async ()=>{
  if (!confirm('Raise emergency alert?')) return;
  try { const s = document.getElementById('sirenLoud'); s.currentTime=0; s.volume=1.0; s.play().catch(()=>{}); } catch(e){}
  let lat=null, lon=null;
  try { const pos = await new Promise((res,rej)=> navigator.geolocation.getCurrentPosition(res, rej, { timeout:4000 })); lat=pos.coords.latitude; lon=pos.coords.longitude; } catch(e){}
  await fetch('/api/push/sendAll', { method:'POST', headers:{'Content-Type':'application/json'}, body: JSON.stringify({ RaisedBy:'Someone', Message:'Help requested', Lat:lat, Lon:lon }) });
});
