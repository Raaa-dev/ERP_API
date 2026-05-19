// File: CMG_Retail_ERP_Service.Repositories/BaseRepository.cs (NO CHANGES NEEDED)

using CMG_Retail_ERP_Service.Exceptions;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace CMG_Retail_ERP_Service.Repositories
{
    public abstract class BaseRepository
    {
        // Protected abstract property requires implementation in derived class
        protected abstract DbContext Context { get; }

        protected async Task ExecuteInTransactionAsync(Func<Task> operation)
        {
            await using var transaction = await Context.Database.BeginTransactionAsync();
            try
            {
                await operation();
                await transaction.CommitAsync();
            }
            
            catch (PostgresException ex) when (ex.SqlState == "55P03") // row lock
            {
                await transaction.RollbackAsync();
                // Re-throw a custom exception instead of returning, 
                // because this method doesn't return a value
                throw new InvalidOperationException("This record is currently being updated by another user. Please try again later.", ex);
            }
            catch (DbUpdateException ex)
            {
                // Check for the Npgsql exception type
                if (ex.InnerException is Npgsql.PostgresException postgresEx)
                {
                    // 1. Handle Unique Violation (Code 23505)
                    if (postgresEx.SqlState == "23505")
                    {
                        // The name of the unique index or constraint defined in your database schema
                        const string codeUniqueConstraint = "item_master_unique";

                        if (postgresEx.ConstraintName == codeUniqueConstraint)
                        {
                            // ✅ Confirmation: The error came from the DepartmentCode field.
                            throw new ValidationException($"Item code is already exists.");
                        }
                        else if (postgresEx.ConstraintName == "item_barcodes_unique")
                        {
                            throw new ValidationException($"Item barcode is already exists.");

                        }
                        else if (postgresEx.ConstraintName == "supplier_master_name_en_unique")
                        {
                            throw new ValidationException($"Supplier Name English is already exists.");

                        }
                        else if (postgresEx.ConstraintName == "supplier_master_name_kh_trim_check")
                        {
                            throw new ValidationException($"Supplier Name Khmer is already exists.");

                        }
                        else if (postgresEx.ConstraintName == "uq_item_supplier_one_contract")
                        {
                            throw new ValidationException("Duplicate contract found: this item supplier contract already exists.");

                        }
                        else if (postgresEx.ConstraintName == "landing_cost_factor_gl_mapping_code_unique")
                        {
                            throw new ValidationException("GL Mapping Code is already exists.");

                        }
                        else if (postgresEx.ConstraintName == "tax_code_master_unique")
                        {
                            throw new ValidationException($"Tax Code is already exists.");

                        }else if (postgresEx.ConstraintName == "good_receiving_header_unique_do_number")
                        {
                            throw new ValidationException($"DO Number is already exists.");

                        }
                        else
                        {
                            // 🛑 Fallback: The violation came from a different unique field (e.g., ID, or a combined unique index)
                            throw new ValidationException($"A unique record already exists in the system.");
                        }
                    }


                    // 2. Handle Check Violation (Code 23514)
                    else if (postgresEx.SqlState == "23514")
                    {


                        throw new ValidationException(
                              $"Data entered violates a required rule. Detail: {postgresEx.Message}"
                          );

                    }
                    else
                    {
                        // Add the SQL State and Constraint Name to the message for easier debugging/logging
                        var debugMessage = $"Unhandled PostgreSQL error. SQLState: {postgresEx.SqlState}, Constraint: {postgresEx.ConstraintName}, Detail: {postgresEx.Detail}";

                        // Throw a generic Internal Server Error to the user
                        throw new InternalServerException("An unexpected database integrity error occurred. Please contact support.", new Exception(debugMessage));
                    }


                }

                // Default catch for any other DbUpdateException (e.g., connection issues, other integrity errors)
                throw new InternalServerException("An unexpected database error occurred, and the transaction was rolled back.");
            }
            catch (PostgresException ex) when (ex.SqlState == "P0001")
            {
                await transaction.RollbackAsync();

                // Message already comes from RAISE EXCEPTION
                throw new ValidationException(ex.MessageText);
            }
            catch (Exception e)
            {
                await transaction.RollbackAsync();

                throw;
            }

        }


        protected async Task<T> ExecuteInTransactionAsync<T>(Func<Task<T>> operation)
        {
            await using var transaction = await Context.Database.BeginTransactionAsync();
            try
            {
                // Change 2: Await and capture the return value T
                T result = await operation();
                await transaction.CommitAsync();
                return result; // Change 3: Return the captured value
            }
            catch (PostgresException ex) when (ex.SqlState == "55P03") // row lock
            {
                await transaction.RollbackAsync();
                throw new InvalidOperationException("This record is currently being updated by another user. Please try again later.", ex);
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();
                throw;
            }
        }


        protected static Npgsql.PostgresException? FindPostgresException(Exception ex)
        {
            Exception? cur = ex;
            while (cur != null)
            {
                if (cur is Npgsql.PostgresException pgEx)
                    return pgEx;

                cur = cur.InnerException;
            }
            return null;
        }


    }
}