import { Component } from '@angular/core';

@Component({
  selector: 'app-root',
  template: `
    <header>
      <h1>Enrollment Manager</h1>
      <nav>
        <a routerLink="/" routerLinkActive="active">Home</a> |
        <a routerLink="/add" routerLinkActive="active">Add New Enrollment</a>
      </nav>
    </header>
    <main>
      <router-outlet></router-outlet>
    </main>

    <footer>
      <p>&copy; 2025 Enrollment Lite</p>
    </footer>
  `,
  styles: [`
    header { padding: 1rem; background: #3f51b5; color: white; }
    nav a { color: white; margin: 0 10px; text-decoration: none; font-weight: bold; }
    nav a.active { text-decoration: underline; }
    main { padding: 2rem; min-height: 70vh; }
    footer { text-align: center; padding: 1rem; background: #f5f5f5; }
  `]
})
export class AppComponent { }