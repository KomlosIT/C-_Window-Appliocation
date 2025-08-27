create proc customer_list @customer_id nvarchar(50)
as
	begin
		select *, last_name + '' + first_name as customer_name
		from sales.customers
		where
			customer_id= case when @customer_id='' then customer_id else @customer_id end
	end

--execute
exec customer_list''