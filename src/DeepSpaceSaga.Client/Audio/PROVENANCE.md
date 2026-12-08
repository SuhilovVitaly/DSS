# Источник аудио демо

Все девять файлов созданы специально для Deep Space Saga собственным генератором `DemoAudioAssets`. Исходники — осцилляторы, огибающие, детерминированный шум и две оригинальные последовательности нот. Сторонние записи и сэмплы отсутствуют. Рецепт `dss-demo-synth-v1`, seed 4107. Формат PCM16 little-endian, 48000 Гц, стерео.

Для воспроизведения запустите `demo-audio-assets --output <абсолютный каталог>` из проекта Performance. Сверьте итоговые SHA-256 по таблице. Две темы рассчитаны на цикл длительностью 32 секунды.

| Файл | Секунды | SHA-256 |
|---|---:|---|
| ui-confirm.wav | 0.18 | a01b377f1f80a797b21a105088036abf3577f8910ca3447caf293332d75b6b3d |
| dock-complete.wav | 0.65 | 00efbfa0811cb941c70985dbdb4d0a33d900a111f515bbc1c02059b0253716a7 |
| encounter-warning.wav | 0.86 | 364be9218182f35bc7bcc498939b956d962533bb17ea8972b1aee32fc90d1cc3 |
| battle-fire.wav | 0.24 | d0bb94372400aeb663c004051f22b1b43ce4faeb67651133a762e48753b40330 |
| battle-hit.wav | 0.22 | 112c07d92f68bcbcfea5bd8064e8322318cdb67175ff6a9358db98a376f38ead |
| drone-destroyed.wav | 1.15 | 224ba9d8a3409de99a6480c3c34bdf5ad7d5d76cd8a4d2ad9014c3782a96e5bf |
| reward-paid.wav | 0.66 | d1d8c364d4ac8a8da1c832f0fb39c0be0664c83457a67c5d984e9924fa29e85a |
| music-map.wav | 32 | c2c6e2e46dbb7cbc862f7fbb4068f217e9da343ac2280946e2cbf72b50af0571 |
| music-battle.wav | 32 | 4136193ff1fabdf98795366412485f298126d168d3d1d0d78e6b86d64065f441 |
