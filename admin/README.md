# School administration website

The website where admins manage people, classes, subjects, lessons and news. React and TypeScript, built with Vite.
Teachers, students and parents use the mobile app.

## Run it

Start the backend first (see `../backend`), then:

```bash
npm install
npm run dev
```

Open the address it prints and log in with an admin account. Requests to `/api` go to `http://localhost:5102`.
For a backend at another address: `BACKEND_URL=http://localhost:5000 npm run dev`.

## Check it

```bash
npm test        # tests
npm run build   # types and the files for production, in dist/
```

## Put it online

Serve `dist/` and the backend from the same address, over HTTPS:

- `/api` goes to the backend.
- Every other path that is not a file returns `index.html`.

The website has no address of the backend in it, so it needs no CORS and the same files work everywhere.
