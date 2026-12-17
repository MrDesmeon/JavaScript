function Header({ name, tagline, navigation }) {
  return (
    <header className="site-header">
      <div className="container header-inner">
        <a href="#hero" className="brand">
          <div>
            <span className="brand-name">{name}</span>
            <span className="brand-tagline">{tagline}</span>
          </div>
        </a>

        <nav>
          <ul className="main-nav">
            {navigation.map((item) => (
              <li key={item.id}>
                <a href={`#${item.id}`} className="nav-link">
                  {item.label}
                </a>
              </li>
            ))}
          </ul>
        </nav>
      </div>
    </header>
  )
}

export default Header
