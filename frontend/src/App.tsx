
import { useState } from 'react'
import './App.css'

const menuItems = [
  'Genel Bakış',
  'Firmalar',
  'Şubeler',
  'Departmanlar',
  'Personeller',
  'Cihazlar',
  'Vardiyalar',
  'Puantaj',
  'Raporlar',
  'Ayarlar',
]

function App() {
  const [activePage, setActivePage] = useState('Genel Bakış')

  return (
    <div className="app-layout">
      <aside className="sidebar">
        <div className="brand">
          <div className="brand-icon">P</div>
          <div>
            <strong>PDKS</strong>
            <span>Personel Devam Kontrol</span>
          </div>
        </div>

        <nav className="navigation" aria-label="Ana menü">
          {menuItems.map((item) => (
            <button
              key={item}
              type="button"
              className={`nav-item ${activePage === item ? 'active' : ''
                }`}
              onClick={() => setActivePage(item)}
            >
              {item}
            </button>
          ))}
        </nav>

        <div className="sidebar-footer">
          PDKS Yönetim Sistemi
          <span>Geliştirme sürümü</span>
        </div>
      </aside>

      <main className="main-content">
        <header className="topbar">
          <div className="breadcrumb">PDKS / {activePage}</div>
          <div className="environment-label">Geliştirme Ortamı</div>
        </header>

        <section className="page-content">
          <div className="page-heading">
            <div>
              <p className="eyebrow">YÖNETİM PANELİ</p>
              <h1>{activePage}</h1>
              <p className="page-description">
                Personel devam kontrol sisteminin yönetim alanı.
              </p>
            </div>
          </div>

          <div className="welcome-card">
            <div className="welcome-icon">P</div>
            <h2>
              {activePage === 'Genel Bakış'
                ? 'PDKS Yönetim Paneline Hoş Geldiniz'
                : activePage}
            </h2>
            <p>
              {activePage === 'Genel Bakış'
                ? 'Yönetim panelinin temel arayüzü hazır. Firma, şube, personel, cihaz ve puantaj modülleri aşamalı olarak geliştirilecek.'
                : 'Bu modülün gerçek ekranları ve API bağlantıları henüz geliştirilmedi.'}
            </p>
            <span className="development-tag">
              Geliştirme aşamasında
            </span>
          </div>
        </section>
      </main>
    </div>
  )
}

export default App
