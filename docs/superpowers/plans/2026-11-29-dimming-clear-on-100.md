# План: снятие затемнения при 100

Дата: 29.11.2026. Спека: `docs\superpowers\specs\2026-11-29-dimming-clear-on-100.md`.

## Task 1: RED-харнес

- Produces: `tests\verify_dimming_clear_on_100.ps1`.
- Проверить: импорт `ShowWindow`, константа `SW_HIDE`, ветка скрытия,
  отсутствие альфа-нулевого вызова в ветке, порядок `SetWindowPos` →
  `ApplyAlpha`, обновление исчезающего/существующего слоя.
- Expected до исправления: `HARNESS_FAIL=5`.

## Task 2: исправление источника

- Produces: `Desktop Schematics\DimOverlay.cs`.
- Заменить ветку `dimming >= 100` на `ShowWindow(overlay.Handle, SW_HIDE)`.
- Поменять порядок двух последних строк в ветке существующего слоя.
- Expected: новый харнес `HARNESS_FAIL=0`, существующие харнесы зелёные.

## Task 3: релиз `0.0.19.3b`

- В `build\version.txt`: `VERSION=0.0.19.3`, `SUFFIX=b`,
  `DATE=29.11.2026`, `ASSEMBLY=0.0.19.3`.
- Expected `build\set_version.ps1`: `VERSION=0.0.19.3b`,
  `ASSEMBLY=0.0.19.3`, `PATCHED=3+1`.
- Обновить ссылки на версию в README, `.iss`, харнесах версии/установщика,
  spec `2026-11-21-data-policy-and-release.md`, ROADMAP, CHANGELOG.
- Expected: `MSBUILD_EXIT=0`, харнесы зелёные,
  `DS_0.0.19.3b_setup.exe`, деплой `hash match: True`, свежий граф,
  git-коммит без пользовательских данных.
