import { Routes } from '@angular/router';
import { MainLayout } from './layouts/main-layout/main-layout';

export const routes: Routes = [
    // 1. Các trang SỬ DỤNG Layout chung
    {
        path: '',
        loadComponent: () => import('./layouts/main-layout/main-layout').then(m => m.MainLayout)
    },
    // {
    //     path: '',
    //     component: MainLayout,
    //     children: [
    //         { path: '', redirectTo: 'dashboard', pathMatch: 'full' },
    //         // { path: 'dashboard', component: DashboardComponent },
    //     ]
    // },
    {
        path: 'tintuc',
        loadComponent: () => import('./layouts/tintuc/tintuc').then(m => m.TinTuc)
    },
    {
        path: 'gioithieu',
        loadComponent: () => import('./layouts/gioithieu/gioithieu').then(m => m.GioiThieu)
    },
    {
        path: 'hoatdong',
        loadComponent: () => import('./layouts/hoatdong/hoatdong').then(m => m.HoatDong)
    },
    {
        path: 'taotin',
        loadComponent: () => import('./features/tintuc/tintuc-list/tintuc-list').then(m => m.TinTuc)
    },
    {
        path: 'tintuccreate',
        loadComponent: () => import('./features/tintuc/tintuc-edit/tintuc-edit').then(m => m.TinTucEdit)
    },
    //  {
    //     path: 'khachhang',
    //     loadComponent: () => import('').then()
    // },
    //    {
    //     path: 'hoidap',
    //     loadComponent: () => import('').then()
    // },
    //  {
    //     path: 'lienhe',
    //     loadComponent: () => import('').then()
    // },
    // 404 Page
    { path: '**', redirectTo: '' }
];
