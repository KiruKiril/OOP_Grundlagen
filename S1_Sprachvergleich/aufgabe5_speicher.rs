// Aufgabe 5 (Challenge) - Speichermodelle: Rust-Seite.
// Gegenstueck: Aufgabe5_Speicher.py
// Uebersetzen: rustc aufgabe5_speicher.rs && ./aufgabe5_speicher
//              oder auf https://play.rust-lang.org
//
// Gelaufen auf play.rust-lang.org (stable, Edition 2021), da auf diesem Mac
// kein Rust installiert ist. Ausgabe:
//   nach dem Erzeugen:      100000 lebend
//   nach dem Block:         0 lebend  (Ownership, ohne Sammler)
//   verbrauchen() zaehlte 3, danach 0 lebend

use std::sync::atomic::{AtomicUsize, Ordering};

static LEBEND: AtomicUsize = AtomicUsize::new(0);

struct Objekt {
    _nummer: usize,
}

impl Objekt {
    fn neu(nummer: usize) -> Objekt {
        LEBEND.fetch_add(1, Ordering::Relaxed);
        Objekt { _nummer: nummer }
    }
}

// Das Gegenstueck zu __del__ in Python, nur zu einem festen Zeitpunkt.
impl Drop for Objekt {
    fn drop(&mut self) {
        LEBEND.fetch_sub(1, Ordering::Relaxed);
    }
}

fn lebend() -> usize {
    LEBEND.load(Ordering::Relaxed)
}

// haufen geht in den Besitz dieser Funktion ueber und endet mit ihr.
fn verbrauchen(haufen: Vec<Objekt>) -> usize {
    haufen.len()
}

fn main() {
    {
        let haufen: Vec<Objekt> = (0..100_000usize).map(Objekt::neu).collect();
        println!("nach dem Erzeugen:      {} lebend", lebend());
        drop(haufen);
    }
    println!("nach dem Block:         {} lebend  (Ownership, ohne Sammler)",
             lebend());

    let haufen: Vec<Objekt> = (0..3usize).map(Objekt::neu).collect();
    let anzahl = verbrauchen(haufen);
    println!("verbrauchen() zaehlte {}, danach {} lebend", anzahl, lebend());

    // Diese Zeile uebersetzt nicht: haufen gehoert jetzt verbrauchen() und ist
    // hier nicht mehr gueltig. Nachgemessen auf dem Playground, der Compiler
    // meldet: error[E0382]: borrow of moved value: `haufen`
    // println!("{}", haufen.len());

    // Einen Zyklus wie in Python kann man hier nicht nebenbei bauen: zwei
    // Objekte, die aufeinander zeigen, braeuchten Rc und RefCell - und genau
    // dann kann auch in Rust Speicher liegen bleiben.
}
