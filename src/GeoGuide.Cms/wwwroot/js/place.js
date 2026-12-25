// Without the app, Chrome comes back to this page and says so. Safari on iPhone would show an error, so there is no button there.
const openApp = document.getElementById("open-app");
if (openApp && /android/i.test(navigator.userAgent)) {
  const fallback = new URL(location.href);
  fallback.searchParams.set("noApp", "true");
  openApp.href = `intent://${openApp.dataset.link}#Intent;scheme=${openApp.dataset.scheme};` +
    `package=com.geoguide.mobile;S.browser_fallback_url=${encodeURIComponent(fallback.href)};end`;
  openApp.hidden = false;
}

const listen = document.getElementById("listen");
if (listen && "speechSynthesis" in window) {
  const narration = document.getElementById("narration");
  const noVoice = document.getElementById("no-voice");

  // Long texts are cut off by some browsers, so each sentence is spoken by itself.
  const sentences = narration.textContent.match(/[^.!?\n]+[.!?]*/g)?.map(s => s.trim()).filter(Boolean) ?? [];
  let isReading = false;

  // Android writes "vi_VN", other systems "vi-VN".
  const voices = () => speechSynthesis.getVoices();
  const findVoice = () => voices().find(voice => voice.lang.split(/[-_]/)[0].toLowerCase() === narration.lang);

  const show = reading => {
    isReading = reading;
    listen.textContent = reading ? listen.dataset.stop : listen.dataset.listen;
  };

  listen.addEventListener("click", () => {
    speechSynthesis.cancel();
    if (isReading) {
      show(false);
      return;
    }

    const voice = findVoice();
    // The list can still be loading, then the language alone has to be enough.
    if (!voice && voices().length > 0) {
      noVoice.hidden = false;
      return;
    }

    show(true);
    sentences.forEach((sentence, index) => {
      const speech = new SpeechSynthesisUtterance(sentence);
      speech.lang = narration.lang;
      if (voice) {
        speech.voice = voice;
      }
      if (index === sentences.length - 1) {
        speech.onend = () => show(false);
      }
      speech.onerror = event => {
        if (event.error !== "canceled" && event.error !== "interrupted") {
          speechSynthesis.cancel();
          show(false);
          noVoice.hidden = false;
        }
      };
      speechSynthesis.speak(speech);
    });
  });

  addEventListener("pagehide", () => speechSynthesis.cancel());
  listen.hidden = false;
}
