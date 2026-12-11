// Helper JS dán vào trang ChatGPT (DevTools console, hoặc javascript_tool của trình duyệt tích hợp Claude).
// Mất khi tải lại trang -> dán lại sau mỗi lần navigate/reload.
//   await __getNew()        -> {busy, n, w, h, key}: ảnh "Generated image" cuối cùng (key = 12 ký tự cuối URL)
//   await __wait(oldKey)    -> đợi tối đa ~40 s tới khi ChatGPT xong và có ảnh mới (key khác oldKey); gọi lại nếu chưa xong
//   await __b64()           -> base64 PNG của ảnh mới nhất (chuỗi ~2 MB; lưu ra file rồi chạy Tools/art/decode_b64.py)
// Lưu ý: danh sách chat ảo hoá nên n hay đứng yên; so sánh bằng key chứ không bằng n.
window.__imgs = () => [...document.querySelectorAll('img')].filter(i => i.alt && i.alt.startsWith('Generated image') && i.naturalWidth >= 1000);
window.__getNew = async () => {
  const busy = [...document.querySelectorAll('button')].some(b => (b.getAttribute('aria-label') || b.textContent || '').trim() === 'Stop');
  const imgs = __imgs(); const img = imgs[imgs.length - 1];
  return { busy, n: imgs.length, w: img && img.naturalWidth, h: img && img.naturalHeight, key: img && img.src.slice(-12) };
};
window.__wait = async (oldKey) => {
  let r;
  for (let i = 0; i < 8; i++) { r = await __getNew(); if (!r.busy && r.key && r.key !== oldKey) return r; await new Promise(f => setTimeout(f, 5000)); }
  return r;
};
window.__b64 = async () => {
  const imgs = __imgs(); const img = imgs[imgs.length - 1];
  const buf = new Uint8Array(await (await fetch(img.src)).blob().then(b => b.arrayBuffer()));
  let s = ''; for (let i = 0; i < buf.length; i += 32768) s += String.fromCharCode.apply(null, buf.subarray(i, i + 32768));
  return btoa(s);
};
