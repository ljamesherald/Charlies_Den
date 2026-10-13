import { Link, NavLink, Outlet } from "react-router";
import { CultureCup } from "./CultureCup";

export function Layout() {
  return (
    <div className="shell">
      <a className="skip-link" href="#main">
        Skip to content
      </a>

      <header className="site-header">
        <Link to="/" className="brand" aria-label="Charlie's Den home">
          <CultureCup className="brand-mark" fill={0.4} />
          <span className="brand-name">Charlie's Den</span>
        </Link>

        <nav aria-label="Main">
          <NavLink to="/" end>
            Shop plants
          </NavLink>
          {/* Exercise 7 adds a cart link here; Exercise 8 adds the lab batch board. */}
        </nav>
      </header>

      <main id="main" className="site-main">
        <Outlet />
      </main>

      <footer className="site-footer">
        <p>
          Grown in sterile culture, so plants arrive free of snails, algae and pesticides.
        </p>
        <p className="footer-note">A study project built with ASP.NET Core and React.</p>
      </footer>
    </div>
  );
}
