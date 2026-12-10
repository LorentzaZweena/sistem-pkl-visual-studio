import sys
import json


def trapmf(x, a, b, c, d):
    if a == b and x <= a:
        return 1.0
    if c == d and x >= d:
        return 1.0
    if x <= a or x >= d:
        return 0.0
    if b <= x <= c:
        return 1.0
    if a < x < b:
        return (x - a) / (b - a)
    return (d - x) / (d - c)


def trimf(x, a, b, c):
    if x <= a or x >= c:
        return 0.0
    if x == b:
        return 1.0
    if a < x < b:
        return (x - a) / (b - a)
    return (c - x) / (c - b)


def konversi_grade(nilai):
    if nilai >= 81:
        return "A"
    if nilai >= 76:
        return "A-"
    if nilai >= 72:
        return "B+"
    if nilai >= 68:
        return "B"
    if nilai >= 64:
        return "B-"
    if nilai >= 60:
        return "C+"
    if nilai >= 56:
        return "C"
    if nilai >= 41:
        return "D"
    return "E"


def defuzzifikasi_centroid(alpha_rendah, alpha_tinggi):
    """
    Output F5 dan F6 TETAP 2 himpunan (Rendah & Tinggi) pada domain [0..100]:
    - Rendah : trapmf(z, 0, 0, 40, 60)
    - Tinggi : trapmf(z, 40, 60, 100, 100)
    """
    pembilang = 0.0
    penyebut = 0.0

    for i in range(0, 1001):
        z = i / 10.0
        mu_rendah = min(alpha_rendah, trapmf(z, 0, 0, 40, 60))
        mu_tinggi = min(alpha_tinggi, trapmf(z, 40, 60, 100, 100))

        mu_agg = max(mu_rendah, mu_tinggi)

        pembilang += z * mu_agg
        penyebut += mu_agg

    return round(pembilang / penyebut, 2) if penyebut > 0 else 0.0


def hitung_f5_mamdani(soft_skill, hard_skill):
    # Input F5: 3 Himpunan (Rendah, Sedang, Tinggi) pada domain [0..50]
    soft = {
        "rendah": trapmf(soft_skill, 0, 0, 15, 25),
        "sedang": trimf(soft_skill, 15, 25, 35),
        "tinggi": trapmf(soft_skill, 25, 35, 50, 50),
    }
    hard = {
        "rendah": trapmf(hard_skill, 0, 0, 15, 25),
        "sedang": trimf(hard_skill, 15, 25, 35),
        "tinggi": trapmf(hard_skill, 25, 35, 50, 50),
    }

    # 9 Aturan Lengkap [R1..R9] -> Output 2 Kategori (Rendah & Tinggi)
    skor_kategori = {"rendah": 0, "sedang": 1, "tinggi": 2}
    rules_out = {"rendah": [], "tinggi": []}
    rules_log = []

    idx = 1
    for k_soft, mu_s in soft.items():
        for k_hard, mu_h in hard.items():
            alpha = min(mu_s, mu_h)
            total_skor = skor_kategori[k_soft] + skor_kategori[k_hard]
            kesimpulan = "rendah" if total_skor <= 2 else "tinggi"
            rules_out[kesimpulan].append(alpha)
            rules_log.append(
                f"[R{idx}] Soft {k_soft.capitalize()} & Hard {k_hard.capitalize()} -> {kesimpulan.capitalize()} (alpha={round(alpha, 2)})"
            )
            idx += 1

    alpha_rendah = max(rules_out["rendah"])
    alpha_tinggi = max(rules_out["tinggi"])

    nilai_f5 = defuzzifikasi_centroid(alpha_rendah, alpha_tinggi)
    rules_text = "\n".join(rules_log)

    return nilai_f5, alpha_rendah, alpha_tinggi, soft, hard, rules_text


def hitung_f6_mamdani(pelaporan, presentasi, bimbingan):
    # Input F6: 3 Himpunan (Rendah, Sedang, Tinggi)
    lap = {
        "rendah": trapmf(pelaporan, 0, 0, 10, 15),
        "sedang": trimf(pelaporan, 10, 15, 20),
        "tinggi": trapmf(pelaporan, 15, 20, 30, 30),
    }
    pres = {
        "rendah": trapmf(presentasi, 0, 0, 15, 22.5),
        "sedang": trimf(presentasi, 15, 22.5, 30),
        "tinggi": trapmf(presentasi, 22.5, 30, 40, 40),
    }
    bimb = {
        "rendah": trapmf(bimbingan, 0, 0, 10, 15),
        "sedang": trimf(bimbingan, 10, 15, 20),
        "tinggi": trapmf(bimbingan, 15, 20, 30, 30),
    }

    # 27 Aturan Lengkap [R1..R27] -> Output 2 Kategori (Rendah & Tinggi)
    skor_kategori = {"rendah": 0, "sedang": 1, "tinggi": 2}
    rules_out = {"rendah": [], "tinggi": []}
    rules_log = []

    idx = 1
    for k_lap, mu_l in lap.items():
        for k_pres, mu_p in pres.items():
            for k_bimb, mu_b in bimb.items():
                alpha = min(mu_l, mu_p, mu_b)
                total_skor = skor_kategori[k_lap] + skor_kategori[k_pres] + skor_kategori[k_bimb]
                kesimpulan = "rendah" if total_skor <= 3 else "tinggi"
                rules_out[kesimpulan].append(alpha)
                rules_log.append(
                    f"[R{idx}] Lap {k_lap.capitalize()}, Pres {k_pres.capitalize()}, Bimb {k_bimb.capitalize()} -> {kesimpulan.capitalize()} (alpha={round(alpha, 2)})"
                )
                idx += 1

    alpha_rendah = max(rules_out["rendah"])
    alpha_tinggi = max(rules_out["tinggi"])

    nilai_f6 = defuzzifikasi_centroid(alpha_rendah, alpha_tinggi)
    rules_text = "\n".join(rules_log)

    return nilai_f6, alpha_rendah, alpha_tinggi, lap, pres, bimb, rules_text


def hitung_sistem_pkl(soft_skill, hard_skill, pelaporan, presentasi, bimbingan):
    nilai_f5, r5, t5, soft_mu, hard_mu, rules_f5_str = hitung_f5_mamdani(soft_skill, hard_skill)
    nilai_f6, r6, t6, lap_mu, pres_mu, bimb_mu, rules_f6_str = hitung_f6_mamdani(pelaporan, presentasi, bimbingan)

    kontribusi_f5 = round(nilai_f5 * 0.60, 2)
    kontribusi_f6 = round(nilai_f6 * 0.40, 2)
    nilai_akhir = round(kontribusi_f5 + kontribusi_f6, 2)

    grade = konversi_grade(nilai_akhir)
    status = "LULUS" if (nilai_f5 >= 60 and nilai_f6 >= 60 and nilai_akhir >= 60) else "TIDAK LULUS"

    return {
        "metode": "Fuzzy Mamdani (Centroid) - Input F5 & F6 3 Himpunan, Output 2 Himpunan",
        "nilai_f5": nilai_f5,
        "kontribusi_f5_60_persen": kontribusi_f5,
        "nilai_f6": nilai_f6,
        "kontribusi_f6_40_persen": kontribusi_f6,
        "rules_f5": rules_f5_str,
        "rules_f6": rules_f6_str,
        "detail_input": {
            "soft_skill": {k: round(v, 3) for k, v in soft_mu.items()},
            "hard_skill": {k: round(v, 3) for k, v in hard_mu.items()},
            "pelaporan": {k: round(v, 3) for k, v in lap_mu.items()},
            "presentasi": {k: round(v, 3) for k, v in pres_mu.items()},
            "bimbingan": {k: round(v, 3) for k, v in bimb_mu.items()},
        },
        "fuzzifikasi_f5": {
            "kurang": round(r5, 3),
            "cukup": round(nilai_f5, 2),
            "baik": round(t5, 3),
        },
        "fuzzifikasi_f6": {
            "kurang": round(r6, 3),
            "cukup": round(nilai_f6, 2),
            "baik": round(t6, 3),
        },
        "nilai_akhir": nilai_akhir,
        "grade": grade,
        "status": status,
    }


if __name__ == "__main__":
    try:
        args = [float(arg.replace(",", ".")) for arg in sys.argv[1:]]

        if len(args) == 5:
            in_soft, in_hard, in_lap, in_pres, in_bimb = args
        elif len(args) == 2:
            total_f5, total_f6 = args
            in_soft = total_f5 * 0.50
            in_hard = total_f5 * 0.50
            in_lap = total_f6 * 0.30
            in_pres = total_f6 * 0.40
            in_bimb = total_f6 * 0.30
        else:
            raise ValueError(f"Jumlah argumen tidak sesuai ({len(args)} argumen). Gunakan 5 atau 2 argumen.")

        hasil = hitung_sistem_pkl(in_soft, in_hard, in_lap, in_pres, in_bimb)
        print(json.dumps(hasil, indent=2))
    except Exception as e:
        sys.stderr.write(f"Error: {str(e)}\n")
        sys.exit(1)