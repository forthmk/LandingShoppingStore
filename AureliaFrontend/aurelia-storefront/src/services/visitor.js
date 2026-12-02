// Guest identity: a random token kept in localStorage.
// It identifies the shopper's bag and wishlist rows in the database, so no login is needed.
const STORAGE_KEY = 'aurelia.visitorToken';

function newToken() {
  if (crypto?.randomUUID) return crypto.randomUUID();
  // Fallback for older browsers
  return 'xxxxxxxx-xxxx-4xxx-yxxx-xxxxxxxxxxxx'.replace(/[xy]/g, (c) => {
    const r = (Math.random() * 16) | 0;
    return (c === 'x' ? r : (r & 0x3) | 0x8).toString(16);
  });
}

export function getVisitorToken() {
  try {
    let token = localStorage.getItem(STORAGE_KEY);
    if (!token) {
      token = newToken();
      localStorage.setItem(STORAGE_KEY, token);
    }
    return token;
  } catch {
    // Storage blocked (private mode etc.): keep a token for this page load only.
    if (!getVisitorToken.memory) getVisitorToken.memory = newToken();
    return getVisitorToken.memory;
  }
}
