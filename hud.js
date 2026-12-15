let viTriHienTai = 0;
const danhSach = document.getElementById("bannerList");
const tongSoAnh = danhSach.children.length;
let dangChuyen = false;

function chuyenSlide(huong) {
    if (dangChuyen === true) {
        return;
    }
    dangChuyen = true;
    if (huong === 1) {
        viTriHienTai++;
        danhSach.style.transition = "transform 0.5s ease";
        danhSach.style.transform = `translateX(-${viTriHienTai * 100}%)`;
        if (viTriHienTai === tongSoAnh - 1) {
            setTimeout(() => {
                danhSach.style.transition = "none";
                viTriHienTai = 0;
                danhSach.style.transform = `translateX(0%)`;
            }, 500);
        }
    }
    else if (huong === -1) {
        if (viTriHienTai === 0) {
            danhSach.style.transition = "none";
            viTriHienTai = tongSoAnh - 1;
            danhSach.style.transform = `translateX(-${viTriHienTai * 100}%)`;
            void danhSach.offsetHeight;
            setTimeout(() => {
                viTriHienTai--;
                danhSach.style.transition = "transform 0.5s ease";
                danhSach.style.transform = `translateX(-${viTriHienTai * 100}%)`;
            }, 20);
        }
        else {
            viTriHienTai--;
            danhSach.style.transition = "transform 0.5s ease";
            danhSach.style.transform = `translateX(-${viTriHienTai * 100}%)`;
        }
    }
    setTimeout(() => {
        dangChuyen = false;
    }, 500);
}

setInterval(() => {
    chuyenSlide(1);
}, 3000);

function copyMa(maGiamGia, nutBam) {
    navigator.clipboard.writeText(maGiamGia);
    const chuBanDau = nutBam.innerText;
    nutBam.innerText = "Đã copy";
    nutBam.style.backgroundColor = "#1c1c1c";
    setTimeout(() => {
        nutBam.innerText = chuBanDau;
        nutBam.style.backgroundColor = "#e50914";
    }, 2000);
}

function locTheoSan(tenSan, nutBam) {
    const tatCaNut = document.querySelectorAll('.nut-loc');
    tatCaNut.forEach(nut => nut.classList.remove('dang-chon'));
    if (nutBam) {
        nutBam.classList.add('dang-chon');
    }

    const tatCaThe = document.querySelectorAll('.the-deal');
    tatCaThe.forEach(the => {
        const nhanSan = the.querySelector('[class^="nhan-san-"]').innerText.trim();
        if (tenSan === 'tat-ca' || nhanSan.toLowerCase() === tenSan.toLowerCase()) {
            the.style.display = 'flex';
        }
        else {
            the.style.display = 'none';
        }
    });

    const tatCaSanPham = document.querySelectorAll('.the-san-pham');
    tatCaSanPham.forEach(sp => {
        const sanSp = (sp.getAttribute('data-san') || '').trim();
        if (tenSan === 'tat-ca' || sanSp.toLowerCase() === tenSan.toLowerCase()) {
            sp.style.display = 'flex';
        }
        else {
            sp.style.display = 'none';
        }
    });
}

function timKiemDeal() {
    const tuKhoa = document.getElementById("oTimKiem").value.toLowerCase().trim();

    const tatCaNut = document.querySelectorAll('.nut-loc');
    tatCaNut.forEach(nut => nut.classList.remove('dang-chon'));
    if (tatCaNut.length > 0) {
        tatCaNut[0].classList.add('dang-chon');
    }

    const tatCaThe = document.querySelectorAll('.the-deal');
    tatCaThe.forEach(the => {
        const noiDungThe = the.innerText.toLowerCase();
        the.style.display = noiDungThe.includes(tuKhoa) ? 'flex' : 'none';
    });

    const tatCaSanPham = document.querySelectorAll('.the-san-pham');
    tatCaSanPham.forEach(sp => {
        const noiDungSp = sp.innerText.toLowerCase();
        sp.style.display = noiDungSp.includes(tuKhoa) ? 'flex' : 'none';
    });
}

function moMenu() {
    document.getElementById("menuTruot").classList.add("mo-ra");
    document.getElementById("lopPhuMenu").classList.add("hien-thi");
}

function dongMenu() {
    document.getElementById("menuTruot").classList.remove("mo-ra");
    document.getElementById("lopPhuMenu").classList.remove("hien-thi");
}

function locTuMenu(tenSan) {
    dongMenu();
    const tatCaNut = document.querySelectorAll('.nut-loc');
    let nutTuongUng = null;
    tatCaNut.forEach(nut => {
        if (nut.innerText.trim().toLowerCase() === tenSan.toLowerCase()) {
            nutTuongUng = nut;
        }
    });
    locTheoSan(tenSan, nutTuongUng);
}
