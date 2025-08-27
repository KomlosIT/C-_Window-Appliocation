create proc product_cud 
	@product_id nvarchar(50),@product_name nvarchar(50),@brand_id nvarchar(50),@category_id nvarchar(50),
	@model_year nvarchar(50),@list_price nvarchar(50),@cud nvarchar(50)
	as
		begin
			Declare @status nvarchar(50)='Succeed',@message nvarchar(50)='Your transaction is complete!'
			begin try
				if(@cud='C')
				begin
					insert into production.products values(
					@product_name,@brand_id,@category_id,@model_year,@list_price)
				end
				else if(@cud='U')
				begin
					update production.products set product_name=@product_name,brand_id=@brand_id,
					category_id=@category_id,model_year=@model_year,list_price=@list_price
					where product_id=@product_id
				end
				else if(@cud='D')
				begin
					delete from production.products where product_id=@product_id
				end
				else
				begin
					set @status='Error'
					set @message='Invalid action'
				end
			end try
			begin catch
				set @status='Error'
				set @message='Something went wrong!' + ERROR_MESSAGE()
			end catch

			select @status as status, @message as message

		end