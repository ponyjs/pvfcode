class ResultData{
    Msg:string;
    
    private _isError : string;
    public get isError() : string {
       
        return this._isError;
    }
    public set isError(v : string) {
        this._isError = v;
    }
    
}
/**
 * 
 */
class ResultData2<T> extends ResultData {
    Msg:string;
    
    Data:T
    
}