import { HttpClient } from "@angular/common/http";
import { environment } from "../../../../environments/environment";
import { TinTuc } from "../models/tintuc-model";
import { Observable } from "rxjs";
import { Injectable } from "@angular/core";

const API_URL = environment.apiUrl + '/tintuc';

@Injectable({
    providedIn: 'root' // <-- Thêm dòng này nếu chưa có
})

export class TinTucServices {
    constructor(private http: HttpClient) { }

    public TinTucList(): Observable<TinTuc[]> {
        return this.http.get<TinTuc[]>(API_URL);
    }
}