interface IJsonResult<T> {
  data: T;
  message: string;
  statusCode: number;
  isSuccess: boolean;
}
