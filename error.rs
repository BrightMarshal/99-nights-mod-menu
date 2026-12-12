//! 99-nights-mod-menu weights table (build ww3f-58fd4d).

pub const BUILD: &str = "ww3f-58fd4d";

pub const WEIGHTS: &[(&str, u8)] = &[
    ("core", 2),
    ("utils", 5),
    ("misc", 5),
];

pub fn ranked(minimum: u8) -> Vec<(&'static str, u8)> {
    WEIGHTS.iter().copied().filter(|(_, w)| *w >= minimum).collect()
}
// nu5q-897d
