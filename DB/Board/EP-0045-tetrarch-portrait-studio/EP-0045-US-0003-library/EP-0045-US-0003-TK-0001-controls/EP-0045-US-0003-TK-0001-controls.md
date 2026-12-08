---
epic: EP-0045-tetrarch-portrait-studio
story: EP-0045-US-0003-library
ticket: EP-0045-US-0003-TK-0001-controls
implementation_status: pending_art_review
layer: tooling
---
# Три контрольных портрета

## Результат и приёмка

Три новых формы и по три варианта черт и волос, три пресета, палитры и листы сочетаний согласно разделам 5 и 7. Требуется решение заказчика по мастеру.

[Контракт](../../Specification.md) · [История](../EP-0045-US-0003-library.md)

Реализация находится в `tools/Tetrarch.FaceStudio`. Исходная живопись хранится в `Art/Sources`, подготовка паспортов — в `Art/bake_paint.py`, поставочные слои — в `Library`. Приёмка проходит по реальным PNG редактора. В сборке 0.3.0 после замечания заказчика применён единый тон кожи с выравниванием краёв черт. На 98 программных проверках и 1198 измерениях стыков ошибок не обнаружено. Три пресета предъявлены повторно. [Крупный план](D:/DeepSpaceSaga/artifacts/validation/tetrarch-face-studio/20261203-universal-1796323600905/review/Skin-details.png) · [Сравнение с предыдущей редакцией](D:/DeepSpaceSaga/artifacts/validation/tetrarch-face-studio/20261203-universal-1796323600905/review/Skin-before-after.png).
