create proc populateForCombox @Id nvarchar(50)
	as
		begin
			select * , last_name + ' ' + first_name as customer_name from sales.customers
			select * , last_name + ' ' + first_name as staff_name from sales.staffs
			select * from sales.stores
			select * from production.categories
			select * from production.brands
		end