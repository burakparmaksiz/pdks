
import { NavLink, Route, Routes, Navigate } from 'react-router'
import CompaniesPage from './pages/CompaniesPage'
import './App.css'

const menuItems = [
  { title: 'Genel Bakış', path: '/' },
  { title: 'Firmalar', path: '/firmalar' },
  { title: 'Şubeler', path: '/subeler' },
  { title: 'Departmanlar', path: '/departmanlar' },
  { title: 'Personeller', path: '/personeller' },
  { title: 'Cihazlar', path: '/cihazlar' },
  { title: 'Vardiyalar', path: '/vardiyalar' },
  { title: 'Puantaj', path: '/puantaj' },
  { title: 'Raporlar', path: '/raporlar' },
  { title: 'Ayarlar', path: '/ayarlar' },
]

function Page({ title }: { title: string }) {
  const isHome = title === 'Genel Bakış'

  return (
    <>
      <header className="topbar">
        <div className="breadcrumb">PDKS / {title}</div>
        <div className="environment-label">Geliştirme Ortamı</div>
      </header>

      <section className="page-content">
        <div className="page-heading">
          <p className="eyebrow">YÖNETİM PANELİ</p>
          <h1>{title}</h1>
          <p className="page-description">
            Personel devam kontrol sisteminin yönetim alanı.
          </p>
        </div>

        <div className="welcome-card">
          <div className="welcome-icon">P</div>
          <h2>
            {isHome
              ? 'PDKS Yönetim Paneline Hoş Geldiniz'
              : title}
          </h2>
          <p>
            {isHome
              ? 'Yönetim panelinin temel arayüzü hazır. Firma, şube, personel, cihaz ve puantaj modülleri aşamalı olarak geliştirilecek.'
              : 'Bu modülün gerçek ekranları ve API bağlantıları henüz geliştirilmedi.'}
          </p>
          <span className="development-tag">
            Geliştirme aşamasında
          </span>
        </div>
      </section>
    </>
  )
}

function App() {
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
            <NavLink
              key={item.path}
              to={item.path}
              end={item.path === '/'}
              className={({ isActive }) =>
                `nav-item ${isActive ? 'active' : ''}`
              }
            >
              {item.title}
            </NavLink>
          ))}
        </nav>

        <div className="sidebar-footer">
          PDKS Yönetim Sistemi
          <span>Geliştirme sürümü</span>
        </div>
      </aside>

      <main className="main-content">
        <Routes>
          <Route path="/firmalar" element={<CompaniesPage />} />

          {menuItems
            .filter((item) => item.path !== '/firmalar')
            .map((item) => (
              <Route
                key={item.path}
                path={item.path}
                element={<Page title={item.title} />}
              />
            ))}

          <Route path="*" element={<Navigate to="/" replace />} />
        </Routes>
      </main>
    </div>
  )
}

export default App
