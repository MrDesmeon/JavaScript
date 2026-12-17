function Footer({ name, shortDescription, location, email, foundedYear, footer }) {
  return (
    <footer className="site-footer">
      <div className="container">
        <div className="footer-grid">
          <div className="footer-col">
            <div className="footer-brand">
              <span className="brand-name">{name}</span>
            </div>
            <p className="footer-text">{shortDescription}</p>
          </div>

          <div className="footer-col">
            <h4>Разделы</h4>
            <ul className="footer-links">
              {footer.links.map((link) => (
                <li key={link.href}>
                  <a href={link.href}>{link.label}</a>
                </li>
              ))}
            </ul>
          </div>

          <div className="footer-col">
            <h4>Контакты</h4>
            <ul className="footer-links">
              <li>{location}</li>
              <li>
                <a href={`mailto:${email}`}>{email}</a>
              </li>
            </ul>
          </div>
        </div>

        <div className="footer-bottom">
          <span>
            © {new Date().getFullYear()} {name}, с {foundedYear} года
          </span>
          <span>{footer.copyrightNote}</span>
        </div>
      </div>
    </footer>
  )
}

export default Footer
