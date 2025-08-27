create proc order_ins @customer_id nvarchar(50), @order_date nvarchar(50),
	@store_id nvarchar(50),@staff_id nvarchar(50),@itemObj nvarchar(max)
	as
	begin

		declare @status nvarchar(50)='Succeed', @messaage nvarchar(50)='Your transaction is completed!'

		begin tran trn_order
		begin try

			declare @order_id int, @item_id nvarchar(50), @product_id nvarchar(50),@quantity int,@list_price decimal(10,2),@discount decimal(4,2)
			insert into sales.orders values(@customer_id,'4',@order_date,GETDATE(),GETDATE(),@store_id,@staff_id)
			set @order_id = SCOPE_IDENTITY()
			declare cursor_order cursor for
			select * from openjson(@itemObj) with (item_id nvarchar(50), product_id nvarchar(50), quantity int, list_price decimal(10,2),discount decimal(4,2))
			open cursor_order
			fetch next from cursor_order into @item_id,@product_id,@quantity,@list_price,@discount
			while(@@FETCH_STATUS=0)
			begin

				declare @av_qty int
				select @av_qty= quantity from production.stocks where store_id=@store_id and product_id=@product_id
				if(@av_qty>=@quantity)
				begin
					update production.stocks set quantity=quantity-@quantity where product_id=@product_id and store_id=@store_id
					insert into sales.order_items values(@order_id,@item_id,@product_id,@quantity,@list_price,@discount)
				end
				else
				begin
					RAISERROR ('Product is over amount!',16,1)
				end

				fetch next from cursor_order into @item_id,@product_id,@quantity,@list_price,@discount
			end

			commit tran trn_order
		end try
		begin catch 
			set @status='Error'
			set @messaage=ERROR_MESSAGE()
			rollback tran trn_order
		end catch

		close cursor_order
		deallocate cursor_order
		select @status as status, @messaage as message

	end