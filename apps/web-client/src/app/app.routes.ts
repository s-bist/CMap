import { Route } from '@angular/router';

export const appRoutes: Route[] = [
  { 
    path: '', 
    pathMatch: 'full', 
    redirectTo: 'login'
  },
  { 
    path: 'login', 
    loadComponent: () => import('@cmap/feature-auth').then(m => m.LoginComponent) 
  },
  { 
    path: 'dashboard', 
    loadComponent: () => import('@cmap/feature-dashboard').then(m => m.DashboardComponent),
    children: [
      {
        path: 'create-client',
        loadComponent: () => import('@cmap/feature-client').then(m => m.CreateClientComponent)
      }
    ]
  }
];