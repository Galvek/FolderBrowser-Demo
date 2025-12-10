import FolderBrowser from './pages/FolderBrowser.js';
import NotFound from './pages/NotFound.js';

const routes = [
    { path: "/", view: FolderBrowser },
    { path: "/folderBrowser", view: FolderBrowser }
];

export default function router() {
    let path = window.location.pathname;

    if (path.endsWith("/index.html")) {
        path = "/";
    }

    const match = routes.find(r => r.path === path);

    const view = match ? match.view : NotFound;

    document.getElementById('app').innerHTML = view();
}