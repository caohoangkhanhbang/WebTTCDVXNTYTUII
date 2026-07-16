import { HttpClient } from "@angular/common/http";
import { Injectable } from "@angular/core";
import { Observable } from "rxjs";
import { NangLucXetNghiem } from "./main.model";
import { HoatDongNoiBat } from "./main.model";

const API_URL = "https://localhost:7234/api/NangLucXetNghiem";

@Injectable({
    providedIn: 'root'
})

export class MainServices {

    constructor(private http: HttpClient) {
    }

    getNangLucXetNghiem(): Observable<NangLucXetNghiem[]> {
        return this.http.get<NangLucXetNghiem[]>(`${API_URL}/nang-luc-xet-nghiem`);
    }

    getHoatDongNoiBat(): Observable<HoatDongNoiBat[]> {
        return this.http.get<HoatDongNoiBat[]>(`${API_URL}/hoat-dong-noi-bat`);
    }

}