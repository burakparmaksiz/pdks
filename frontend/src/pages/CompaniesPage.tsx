
function CompaniesPage() {
    return (
        <>
            <header className="topbar">
                <div className="breadcrumb">
                    PDKS / Firmalar
                </div>

                <div className="environment-label">
                    Geliştirme Ortamı
                </div>
            </header>

            <section className="page-content">
                <div className="page-heading">
                    <p className="eyebrow">
                        FİRMA YÖNETİMİ
                    </p>

                    <h1>Firmalar</h1>

                    <p className="page-description">
                        PDKS sistemindeki firmaların yönetileceği alan.
                    </p>
                </div>

                <div className="welcome-card">
                    <div className="welcome-icon">
                        P
                    </div>

                    <h2>Firma Yönetimi</h2>

                    <p>
                        Firma yönetimi sayfasının temel yapısı
                        oluşturuldu. Firma kayıtları, şubeler
                        ve yetkilendirme işlemleri sonraki
                        geliştirme aşamalarında eklenecek.
                    </p>

                    <span className="development-tag">
                        Geliştirme aşamasında
                    </span>
                </div>
            </section>
        </>
    )
}

export default CompaniesPage
