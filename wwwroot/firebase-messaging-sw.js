importScripts('https://www.gstatic.com/firebasejs/10.14.0/firebase-app-compat.js');
importScripts('https://www.gstatic.com/firebasejs/10.14.0/firebase-messaging-compat.js');

firebase.initializeApp({"apiKey": "AIzaSyCG3HaEVpIBBknlDnf7U1yGzQ9U3NlhjGA", "authDomain": "ramanahallihelpline.firebaseapp.com", "projectId": "ramanahallihelpline", "storageBucket": "ramanahallihelpline.firebasestorage.app", "messagingSenderId": "639001526681", "appId": "1:639001526681:web:102008eff38c9edd8ed308"});

const messaging = firebase.messaging();

messaging.onBackgroundMessage(function(payload) {
  const title = payload.notification?.title || 'Ramanahalli Alert';
  const options = { body: payload.notification?.body || 'Help requested', tag:'village-alert', renotify:true };
  self.registration.showNotification(title, options);
});
