import { Routes } from '@angular/router';
import { MainLayout } from './layouts/main-layout/main-layout';

export const routes: Routes = [
    // 1. Các trang SỬ DỤNG Layout chung
    {
        path: '',
        component: MainLayout,
        children: [
            { path: '', redirectTo: 'dashboard', pathMatch: 'full' },
            // { path: 'dashboard', component: DashboardComponent },
            // { path: 'profile', component: ProfileComponent }
        ]
    },

    // 2. Các trang KHÔNG sử dụng Layout chung (Ví dụ: Trang Login, Register)
    // { path: 'login', component: LoginComponent },

    // 404 Page
    { path: '**', redirectTo: 'dashboard' }
];
