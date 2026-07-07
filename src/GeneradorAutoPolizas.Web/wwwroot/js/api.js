const API = {
  async get(url) {
    const res = await fetch(url);
    const data = await res.json();
    if (!res.ok) throw data.error || data;
    return data;
  },

  async post(url, body) {
    const opts = {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' }
    };
    if (body && !(body instanceof FormData)) {
      opts.body = JSON.stringify(body);
    }
    const res = await fetch(url, opts);
    const data = await res.json();
    if (!res.ok) throw data.error || data;
    return data;
  },

  async upload(url, file) {
    const formData = new FormData();
    formData.append('file', file);
    const res = await fetch(url, { method: 'POST', body: formData });
    const data = await res.json();
    if (!res.ok) throw data.error || data;
    return data;
  },

  async uploadMultiple(url, files) {
    const formData = new FormData();
    files.forEach(f => formData.append('files', f));
    const res = await fetch(url, { method: 'POST', body: formData });
    const data = await res.json();
    if (!res.ok) throw data.error || data;
    return data;
  }
};
