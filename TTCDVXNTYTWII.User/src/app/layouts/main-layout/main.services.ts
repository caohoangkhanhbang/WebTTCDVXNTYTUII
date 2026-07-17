import { HttpClient } from "@angular/common/http";
import { Injectable } from "@angular/core";
import { Observable } from "rxjs";
import { NangLucXetNghiem, HoatDongNoiBat, DoiTac } from "./main.model";
import { environment } from "../../../environments/environment";

const API_URL = environment.apiUrl + '/NangLucXetNghiem';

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

    getDoiTac(): Observable<DoiTac[]> {
        return this.http.get<DoiTac[]>(`${API_URL}/doi-tac`);
    }

}