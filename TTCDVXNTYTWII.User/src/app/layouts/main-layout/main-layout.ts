import { Component, OnInit } from '@angular/core';
import { MainServices } from './main.services';
import { DoiTac, HoatDongNoiBat, NangLucXetNghiem } from './main.model';
import { environment } from '../../../environments/environment';
import { CommonModule } from '@angular/common';
import { signal } from '@angular/core';

@Component({
  selector: 'app-main-layout',
  standalone: true,
  imports: [
    CommonModule
  ],
  templateUrl: './main-layout.html',
  styleUrl: './main-layout.css',
})
export class MainLayout implements OnInit {

  NangLucXetNghiem = signal<NangLucXetNghiem[]>([]);
  HoatDongNoiBat = signal<HoatDongNoiBat[]>([]);
  DoiTac: DoiTac[] = [];
  isLoading: boolean = true;
  error: string = "";
  readonly baseCdnUrl = environment.cdnUrl;

  constructor(private mainServices: MainServices) { }

  ngOnInit(): void {
    this.getNangLuc();
    this.getHoatDongNoiBat();
    // this.getDoiTac();
  }

  getNangLuc() {
    this.mainServices.getNangLucXetNghiem().subscribe({
      next: (data) => {
        this.NangLucXetNghiem.set(data);
        this.isLoading = false;
      },
      error: (err) => {
        this.isLoading = false;
        this.error = err;
      }
    });
  }

  getHoatDongNoiBat() {
    this.mainServices.getHoatDongNoiBat().subscribe({
      next: (data) => {
        this.HoatDongNoiBat.set(data);
        this.isLoading = false;
      },
      error: (err) => {
        this.isLoading = false;
        this.error = err;
      }
    });
  }

  getDoiTac() {
    this.mainServices.getDoiTac().subscribe({
      next: (data) => {
        this.DoiTac = data;
        this.isLoading = false;
      },
      error: (err) => {
        this.isLoading = false;
        this.error = err;
      }
    });
  }
}
