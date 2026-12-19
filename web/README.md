# Web UI

A lightweight web front-end for the Property Management System: white with light-blue accents, and no build step.

| Page | File |
|------|------|
| Landing page | `index.html` |
| Login | `login.html` |
| Dashboard | `dashboard.html` |

Shared styles are in `style.css`.

## Run

Open `index.html` in a browser, or serve the folder:

```
python -m http.server 5250 --directory web
```

The pages are a UI preview with sample data. Login accepts any username and password and opens the dashboard.
