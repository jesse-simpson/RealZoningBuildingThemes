import { useEffect, useMemo, useState } from "react";
import classNames from "classnames";
import { Tooltip } from "cs2/ui";
import {
  ALL_ICON, CUSTOM_ALL, CustomSource, THEME_ROWS, THEMES, USE_GROUPS, ZoneDef, customKey, customOn, selectedThemes, sourceName, themeName, themeRowName, useGroupName, useName, withThemes,
} from "model";
import { TextInput } from "vanilla";
import { t } from "i18n";
import { Checkbox, Chip, IconToggle, RangeSlider, RangeStepper, Segmented, Stepper, Switch } from "./controls";
import customIcon from "../images/custom.svg";
import controls from "./controls.module.scss";
import styles from "./ZonePanel.module.scss";

const SETBACK_CLASSES = ["attached", "narrow", "detached"];
const FRONT_CLASSES = ["buildto", "shallow", "deep"];

const HEIGHT_MAX = 60; // the slider's top end means "no maximum"

// Density slider stops, homes per acre: fine steps at the low end, where house types differ by a
// few homes, coarser above. The last stop means "no maximum". In-game residential density runs
// from about 3 (detached houses) to about 1,000 (high density, level 5).
const DENSITY_STOPS = [0, 2, 4, 6, 8, 10, 12, 15, 20, 25, 30, 40, 50, 60, 70, 80, 90, 100, 125, 150, 175, 200, 250, 300, 350, 400, 500, 600, 800, 1000];
const DENSITY_TOP = DENSITY_STOPS.length - 1;
const densityStop = (v?: number | null, fallback = 0) => {
  if (v == null) return fallback;
  let best = 0;
  DENSITY_STOPS.forEach((s, i) => { if (Math.abs(s - v) < Math.abs(DENSITY_STOPS[best] - v)) best = i; });
  return best;
};

interface Props {
  zone: ZoneDef;
  installed: Set<string>;
  sources: CustomSource[];
  onChange: (z: ZoneDef) => void;
}

/** The Zone rules column, in the mockup's order of prominence. */
export const RulesEditor = ({ zone, installed, sources, onChange }: Props) => {
  // Packs and DLC a player lacks are hidden; the base game themes always show.
  const themes = useMemo(() => THEMES.filter((t) => t.row === "theme" || installed.has(t.key)), [installed]);
  const hasCustom = sources.length > 0;
  const keys = useMemo(() => [...themes.map((t) => t.key), ...(hasCustom ? [CUSTOM_ALL] : [])], [themes, hasCustom]);
  const on = selectedThemes(zone, keys);

  const toggleUse = (u: string) =>
    onChange({ ...zone, uses: zone.uses.includes(u) ? zone.uses.filter((x) => x !== u) : [...zone.uses, u] });

  const setThemes = (next: Set<string>) => onChange(withThemes(zone, next, keys));
  const toggleTheme = (k: string) => {
    const next = new Set(on);
    if (next.has(k)) next.delete(k);
    else next.add(k);
    setThemes(next);
  };
  const toggleRow = (rowKeys: string[]) => {
    const allOn = rowKeys.every((k) => on.has(k));
    const next = new Set(on);
    rowKeys.forEach((k) => (allOn ? next.delete(k) : next.add(k)));
    setThemes(next);
  };

  // Custom buildings: all at once, or source by source.
  const customCount = sources.filter((src) => customOn(on, src.source)).length;
  const clearCustom = (next: Set<string>) => [...next].forEach((k) => k.startsWith("custom:") && next.delete(k));
  const toggleAllCustom = () => {
    const next = new Set(on);
    const wasAll = on.has(CUSTOM_ALL);
    clearCustom(next);
    if (!wasAll) next.add(CUSTOM_ALL);
    setThemes(next);
  };
  const toggleSource = (source: string) => {
    const next = new Set(on);
    const wasOn = customOn(on, source);
    clearCustom(next);
    sources.forEach((src) => {
      const keep = src.source === source ? !wasOn : customOn(on, src.source);
      if (keep) next.add(customKey(src.source));
    });
    if (sources.every((src) => next.has(customKey(src.source)))) {
      clearCustom(next);
      next.add(CUSTOM_ALL);
    }
    setThemes(next);
  };

  const low = zone.minHeight ?? 0;
  const high = zone.maxHeight ?? HEIGHT_MAX;
  const densityLow = densityStop(zone.minDensity, 0);
  const densityHigh = densityStop(zone.maxDensity, DENSITY_TOP);

  return (
    <div className={styles.rules}>
      <Section title={t("Rules.Use")}>
        {USE_GROUPS.map((g) => (
          <div key={g.label} className={styles.useGroup}>
            <div className={styles.useLabel}>{useGroupName(g.label)}</div>
            <div className={styles.wrapRow}>
              {g.items.map(([k]) => (
                <Chip key={k} on={zone.uses.includes(k)} onClick={() => toggleUse(k)}>
                  {useName(k)}
                </Chip>
              ))}
            </div>
          </div>
        ))}
        {zone.uses.length === 0 ? <div className={styles.hint}>{t("Rules.NoUse")}</div> : null}
      </Section>

      <Section title={t("Rules.Themes")} aside={zone.themes.length === 0 ? t("Rules.AnyTheme") : t("Rules.ThemesCount", { on: keys.filter((k) => on.has(k)).length + (on.has(CUSTOM_ALL) ? 0 : customCount), all: keys.length })}>
        {THEME_ROWS.map(({ row }) => {
          const defs = themes.filter((d) => d.row === row);
          if (defs.length === 0) return null;
          const rowKeys = defs.map((d) => d.key);
          return (
            <div key={row} className={styles.themeRow}>
              <div className={styles.themeRowLabel}>{themeRowName(row)}</div>
              <div className={styles.wrapRow}>
                <IconToggle on={rowKeys.every((k) => on.has(k))} isAll src={ALL_ICON} label={t("Rules.AllInRow")} onClick={() => toggleRow(rowKeys)} />
                {defs.map((d) => (
                  <IconToggle key={d.key} on={on.has(d.key)} src={d.icon} label={themeName(d.key)} onClick={() => toggleTheme(d.key)} />
                ))}
              </div>
            </div>
          );
        })}
        {hasCustom ? <CustomRow sources={sources} on={on} count={customCount} onAll={toggleAllCustom} onSource={toggleSource} /> : null}
      </Section>

      <Section title={t("Rules.Shape")}>
        <div className={styles.heightRow}>
          <div className={styles.optionRowTight}>
            <div className={styles.optionLabel}>{t("Rules.Height")}</div>
            <div className={styles.heightValue}>{heightText(zone.minHeight, zone.maxHeight)}</div>
          </div>
          <RangeSlider
            min={0}
            max={HEIGHT_MAX}
            low={low}
            high={high}
            onChange={(l, h) => onChange({ ...zone, minHeight: l <= 0 ? null : l, maxHeight: h >= HEIGHT_MAX ? null : h })}
          />
        </div>
        <div className={styles.heightRow}>
          <div className={styles.optionRowTight}>
            <Tooltip tooltip={t("Rules.DensityTip")}>
              <div className={styles.optionLabel}>{t("Rules.Density")}</div>
            </Tooltip>
            <div className={styles.heightValue}>{densityText(zone.minDensity, zone.maxDensity)}</div>
          </div>
          <RangeSlider
            min={0}
            max={DENSITY_TOP}
            low={densityLow}
            high={densityHigh}
            onChange={(l, h) => onChange({ ...zone, minDensity: l <= 0 ? null : DENSITY_STOPS[l], maxDensity: h >= DENSITY_TOP ? null : DENSITY_STOPS[h] })}
          />
        </div>
        <LotRange label={t("Rules.LotWidth")} tip={t("Rules.LotWidthTip")} min={zone.minLotWidth} max={zone.maxLotWidth} onChange={(a, b) => onChange({ ...zone, minLotWidth: a, maxLotWidth: b })} />
        <LotRange label={t("Rules.LotDepth")} tip={t("Rules.LotDepthTip")} min={zone.minLotDepth} max={zone.maxLotDepth} onChange={(a, b) => onChange({ ...zone, minLotDepth: a, maxLotDepth: b })} />
        <SetbackRule
          zoneId={zone.id}
          label={t("Rules.Setback")}
          tip={t("Rules.SetbackTip")}
          classes={SETBACK_CLASSES}
          labelKey="Setback"
          on={zone.setbacks}
          min={zone.minSetback}
          max={zone.maxSetback}
          top={20}
          firstMin={0.5}
          onChange={(on, min, max) => onChange({ ...zone, setbacks: on, minSetback: min, maxSetback: max })}
        />
        <SetbackRule
          zoneId={zone.id}
          label={t("Rules.Front")}
          tip={t("Rules.FrontTip")}
          classes={FRONT_CLASSES}
          labelKey="Front"
          on={zone.fronts}
          min={zone.minFront}
          max={zone.maxFront}
          top={30}
          firstMin={1}
          onChange={(on, min, max) => onChange({ ...zone, fronts: on, minFront: min, maxFront: max })}
        />
        <div className={styles.optionRow}>
          <Tooltip tooltip={t("Rules.ParkingTip")}>
            <div className={styles.optionLabel}>{t("Rules.Parking")}</div>
          </Tooltip>
          <Segmented
            small
            value={zone.parking}
            options={[
              ["none", t("Parking.None"), t("Parking.NoneTip")],
              ["onlot", t("Parking.Yes"), t("Parking.YesTip")],
              ["any", t("Common.Any"), t("Parking.AnyTip")],
            ]}
            onChange={(v) => onChange({ ...zone, parking: v })}
          />
        </div>
      </Section>

      <div className={styles.optionRow}>
        <div className={styles.optionLabel}>{t("Rules.PreferSame")}</div>
        <Switch on={zone.preferSameDesign} onChange={(v) => onChange({ ...zone, preferSameDesign: v })} />
      </div>
      <div className={styles.optionRow}>
        <Tooltip tooltip={t("Rules.VarietyTip")}>
          <div className={styles.optionLabel}>{t("Rules.Variety")}</div>
        </Tooltip>
        <Switch on={zone.variety} onChange={(v) => onChange({ ...zone, variety: v })} />
      </div>
      <div className={styles.optionRow}>
        <Tooltip tooltip={t("Rules.FairDepthTip")}>
          <div className={styles.optionLabel}>{t("Rules.FairDepth")}</div>
        </Tooltip>
        <Switch on={zone.fairDepth} onChange={(v) => onChange({ ...zone, fairDepth: v })} />
      </div>
    </div>
  );
};

const densityText = (min?: number | null, max?: number | null) =>
  min != null && max != null ? t("Density.Range", { min, max }) : min != null ? t("Density.Min", { min }) : max != null ? t("Density.Max", { max }) : t("Density.Any");

const heightText = (min?: number | null, max?: number | null) =>
  min != null && max != null ? t("Height.Range", { min, max }) : min != null ? t("Height.Min", { min }) : max != null ? t("Height.Max", { max }) : t("Height.Any");

export const Section = ({ title, aside, children }: { title: string; aside?: string; children: React.ReactNode }) => (
  <div className={styles.section}>
    <div className={styles.sectionHeader}>
      <span>{title}</span>
      {aside ? <span className={styles.sectionAside}>{aside}</span> : null}
    </div>
    <div className={styles.sectionBody}>{children}</div>
  </div>
);

/**
 * Custom buildings in the theme section: one button for all of them, and a searchable list of
 * their sources (custom zones, creator asset packs, single assets) to pick from.
 */
const CustomRow = ({ sources, on, count, onAll, onSource }: { sources: CustomSource[]; on: Set<string>; count: number; onAll: () => void; onSource: (s: string) => void }) => {
  const [open, setOpen] = useState(false);
  const [search, setSearch] = useState("");
  const total = sources.reduce((n, s) => n + s.count, 0);
  const q = search.trim().toLowerCase();
  const shown = q === "" ? sources : sources.filter((s) => sourceName(s.source).toLowerCase().includes(q) || s.modId.includes(q));
  return (
    <div>
      <div className={styles.themeRow}>
        <div className={styles.themeRowLabel}>{themeRowName("custom")}</div>
        <div className={styles.wrapRow}>
          <IconToggle on={on.has(CUSTOM_ALL)} src={customIcon} onClick={onAll} />
          <button className={styles.customToggle} onClick={() => setOpen(!open)}>
            {t("Custom.Sources", { count: count === sources.length ? t("Custom.All") : count, total: sources.length, buildings: total })}
            <img className={styles.customArrow} src={open ? "Media/Glyphs/ThickStrokeArrowUp.svg" : "Media/Glyphs/ThickStrokeArrowDown.svg"} />
          </button>
        </div>
      </div>
      {open ? (
        <div className={styles.customList}>
          <TextInput className={styles.customSearch} value={search} placeholder={t("Custom.Search")} onChange={(e) => setSearch(e.target.value)} />
          {shown.map((s) => (
            <div key={s.source} className={styles.customItem} onClick={() => onSource(s.source)}>
              <Checkbox on={customOn(on, s.source)} onChange={() => undefined /* the row's click toggles it */} />
              <div className={styles.customItemName}>{sourceName(s.source)}</div>
            </div>
          ))}
          {shown.length === 0 ? <div className={styles.hint}>{t("Custom.NoMatch")}</div> : null}
        </div>
      ) : null}
    </div>
  );
};

/**
 * A setback rule (side or front): any combination of classes, Any, or an exact metre range
 * (from, and to under). Exact mode is its own state, so a range with no ends set stays in it.
 */
const SetbackRule = ({ zoneId, label, tip, classes, labelKey, on, min, max, top, firstMin, onChange }: {
  zoneId: string; label: string; tip: string; classes: string[]; labelKey: string; on: string[];
  min?: number | null; max?: number | null; top: number; firstMin: number;
  onChange: (on: string[], min: number | null, max: number | null) => void;
}) => {
  const hasRange = min != null || max != null;
  const [exact, setExact] = useState(hasRange);
  useEffect(() => setExact(hasRange), [zoneId]);
  const showExact = exact || hasRange;
  const toggle = (c: string) => onChange(on.includes(c) ? on.filter((x) => x !== c) : [...on, c], null, null);
  return (
    <>
      <div className={styles.optionRow}>
        <Tooltip tooltip={tip}>
          <div className={styles.optionLabel}>{label}</div>
        </Tooltip>
        <div className={classNames(controls.segmented, controls.segmentedSmall)}>
          {classes.map((c) => (
            <Tooltip key={c} tooltip={t(`${labelKey}.${c}Tip`)}>
              <button className={classNames(controls.segment, !showExact && on.includes(c) && controls.segmentOn)} onClick={() => { setExact(false); toggle(c); }}>
                {t(`${labelKey}.${c}`)}
              </button>
            </Tooltip>
          ))}
          <button
            className={classNames(controls.segment, !showExact && on.length === 0 && controls.segmentOn)}
            onClick={() => { setExact(false); onChange([], null, null); }}
          >
            {t("Common.Any")}
          </button>
          <Tooltip tooltip={t("Rules.ExactTip")}>
            <button
              className={classNames(controls.segment, showExact && controls.segmentOn)}
              onClick={() => { setExact(true); onChange([], min ?? firstMin, max ?? null); }}
            >
              {t("Rules.Exact")}
            </button>
          </Tooltip>
        </div>
      </div>
      {showExact ? (
        <div className={styles.optionRow}>
          <div className={styles.optionLabelDim}>{t("Rules.From")}</div>
          <div className={styles.row}>
            <Stepper value={min ?? -2.5} step={0.5} min={-2.5} max={top} format={(v) => (v <= -2.5 ? t("Rules.NoMin") : t("Rules.Metres", { n: v }))} onChange={(v) => onChange([], v <= -2.5 ? null : v, max ?? null)} />
            <span className={styles.rangeDash}>{t("Rules.ToUnder")}</span>
            <Stepper value={max ?? top} step={0.5} min={-2} max={top} format={(v) => (v >= top ? t("Rules.NoMax") : t("Rules.Metres", { n: v }))} onChange={(v) => onChange([], min ?? null, v >= top ? null : v)} />
          </div>
        </div>
      ) : null}
    </>
  );
};

const LOT_MAX = 10;

/** A lot size range in cells (Find It's arrows at each end); "Any" means no limit on that end. */
const LotRange = ({ label, tip, min, max, onChange }: { label: string; tip: string; min?: number | null; max?: number | null; onChange: (min: number | null, max: number | null) => void }) => (
  <div className={styles.optionRow}>
    <Tooltip tooltip={tip}>
      <div className={styles.optionLabel}>{label}</div>
    </Tooltip>
    <RangeStepper min={min} max={max} limit={LOT_MAX} onChange={onChange} />
  </div>
);
