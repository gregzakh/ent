use std::env;
use std::fs;
use std::path::PathBuf;

fn main() {
    let mut args = env::args_os();
    let _self = args.next();

    let Some(file) = args.next() else {
        usage();
        return;
    };

    if args.next().is_some() {
        usage();
        return;
    }

    let result = (|| -> Result<(), Box<dyn std::error::Error>> {
        let file = PathBuf::from(file).canonicalize()?;
        let buf = fs::read(&file)?;

        let value = entropy(&buf);
        let rounded = (value * 1000.0).round() / 1000.0;

        println!("{rounded:.3} *{}", file.display());

        Ok(())
    })();

    if let Err(e) = result {
        println!("{e}");
    }
}

fn usage() {
    let title = "ent";
    let version = env!("CARGO_PKG_VERSION");
    let description = "file entropy calculator";

    println!("{title} v{version} - {description}");
    println!("Usage: {title} <file>");
}

fn entropy(buf: &[u8]) -> f64 {
    let mut frequencies = [0usize; 256];

    for &byte in buf {
        frequencies[byte as usize] += 1;
    }

    let len = buf.len() as f64;

    if len == 0.0 {
        return 0.0;
    }

    let mut ent = 0.0;

    for count in frequencies {
        if count > 0 {
            let p = count as f64 / len;
            ent -= p * p.log2();
        }
    }

    ent
}
