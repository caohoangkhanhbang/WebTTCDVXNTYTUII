import { Component, OnInit } from '@angular/core';
import { MainServices } from './main.services';
import { HoatDongNoiBat, NangLucXetNghiem } from './main.model';
import { environment } from '../../../environments/environment';

@Component({
  selector: 'app-main-layout',
  standalone: true,
  imports: [],
  templateUrl: './main-layout.html',
  styleUrl: './main-layout.css',
})
export class MainLayout implements OnInit {

  NangLucXetNghiem: NangLucXetNghiem[] = [];
  HoatDongNoiBat: HoatDongNoiBat[] = [];
  isLoading: boolean = true;
  error: string = "";
  readonly baseApiUrl = environment.apiUrl;

  constructor(private mainServices: MainServices) { }

  ngOnInit(): void {
    this.getNangLuc();
  }

  getNangLuc() {
    this.mainServices.getNangLucXetNghiem().subscribe({
      next: (data) => {
        this.NangLucXetNghiem = data;
        this.isLoading = false;
      },
      error: (err) => {
        this.error = err;
      }
    });
  }

  getHoatDongNoiBat() {
    this.mainServices.getHoatDongNoiBat().subscribe({
      next: (data) => {
        this.HoatDongNoiBat = data;
        this.isLoading = false;
      },
      error: (err) => {
        this.error = err;
      }
    });
  }
}
