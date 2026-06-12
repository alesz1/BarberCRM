const CACHE_NAME = 'barbercrm-cache-v1';
const OFFLINE_URL = '/offline.html';

const FILES_TO_CACHE = [
    OFFLINE_URL,
    '/css/site.css',
    '/js/site.js',
    '/icon-192.png',
    '/icon-512.png',
    'https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/css/bootstrap.min.css',
    'https://cdn.jsdelivr.net/npm/bootstrap-icons@1.10.0/font/bootstrap-icons.css'
];

self.addEventListener('install', event => {
    event.waitUntil(
        caches.open(CACHE_NAME).then(cache => {
            return cache.addAll(FILES_TO_CACHE);
        }).then(() => self.skipWaiting())
    );
});

self.addEventListener('activate', event => {
    event.waitUntil(
        caches.keys().then(cacheNames => {
            return Promise.all(
                cacheNames.map(cacheName => {
                    if (cacheName !== CACHE_NAME) {
                        return caches.delete(cacheName);
                    }
                })
            );
        }).then(() => self.clients.claim())
    );
});

self.addEventListener('fetch', event => {
    if (event.request.mode === 'navigate') {
        event.respondWith(
            fetch(event.request).catch(() => {
                return caches.open(CACHE_NAME).then(cache => {
                    return cache.match(OFFLINE_URL);
                });
            })
        );
    } else {
        event.respondWith(
            caches.match(event.request).then(response => {
                return response || fetch(event.request);
            })
        );
    }
});

self.addEventListener('push', event => {
    let payload = event.data ? event.data.text() : 'Nova notificação do BarberCRM!';
    let title = 'BarberCRM Pro';
    
    // Attempt to parse JSON if sent as JSON string
    try {
        const data = JSON.parse(payload);
        title = data.title || title;
        payload = data.message || payload;
    } catch (e) {
        // use default string
    }

    event.waitUntil(
        self.registration.showNotification(title, {
            body: payload,
            icon: '/icon-192.png',
            badge: '/icon-192.png'
        })
    );
});
