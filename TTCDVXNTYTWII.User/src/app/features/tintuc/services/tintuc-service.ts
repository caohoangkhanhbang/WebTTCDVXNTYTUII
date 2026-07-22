import { HttpClient } from "@angular/common/http";
import { environment } from "../../../../environments/environment";
import { TinTuc } from "../models/tintuc-model";
import { Observable } from "rxjs";

const API_URL = environment.apiUrl + '/tintuc';

export class TinTucServices {
    constructor(private http: HttpClient) { }

    public TinTucList(): Observable<TinTuc[]> {
        return this.http.get<TinTuc[]>(API_URL);
    }
}