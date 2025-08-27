-- create tables
Create table tbl_stock(
  product_id nvarchar(50),
  available_qty int
);
go
create table tbl_sale(
  sale_id int identity primary key,
  product_id nvarchar(50),
  sale_qty int
);

-- insert datas
insert into tbl_stock values('1',100),('2',200)

-- view tables
select * from tbl_stock
select * from tbl_sale


begin transaction trn_sale
begin try
  
  Declare @sale_json nvarchar(max)
  set @sale_json=
  '[
    {"product_id":"1","sale_qty": 5},
    {"product_id":"2","sale_qty": 10}
  ]
  '

  declare @product_id nvarchar(50),@sale_qty int
  declare sale_cursor cursor for
  select * from openjson(@sale_json)with(product_id nvarchar(50),sale_qty int)
  open sale_cursor
  fetch next from sale_cursor into @product_id,@sale_qty
  while(@@FETCH_STATUS = 0)
  begin
  
    declare @av_qty int
    select @av_qty=available_qty from tbl_stock where product_id=@product_id
    if(@av_qty>=@sale_qty)
    begin
      insert into tbl_sale values(@product_id,@sale_qty)
      update tbl_stock set available_qty=available_qty - @sale_qty where product_id=@product_id
    end
    else 
    begin
      RAISERROR('Product is over amount !',16,1)
    end
    fetch next from sale_cursor into @product_id,@sale_qty
  end

  commit transaction trn_sale

end try
begin catch
  rollback transaction trn_sale
end catch

close sale_cursor
deallocate sale_cursor



--delete from tbl_sale
--delete from tbl_stock