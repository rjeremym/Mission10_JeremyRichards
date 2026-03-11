import { useEffect, useState } from "react";
import type { bowler } from "./types/bowler";

function BowlerList () 
{
    const[bowlers, setBowlers] = useState<bowler[]>([]);

    // get bowlers from API once on load
    useEffect(() => 
        {
        const fetchBowlers = async () => 
            {
                const response = await fetch("https://localhost:5000/Bowlers");
                const data = await response.json();
                setBowlers(data);
        
            }
        fetchBowlers();

        }, [])


    
    return(
        <>
        <table>
            <thead>
                <tr>
                    <th>Bowler Name</th>
                    <th>Team Name</th>
                    <th>Address</th>
                    <th>City</th>
                    <th>State</th>
                    <th>Zip</th>
                    <th>Phone Number</th>
                </tr>
            </thead>
            <tbody>
                {
                    bowlers.map((b) => (
                        <tr key={b.bowlerId}>
                            <td>{b.bowlerName}</td>
                            <td>{b.teamName}</td>
                            <td>{b.address}</td>
                            <td>{b.city}</td>
                            <td>{b.state}</td>
                            <td>{b.zip}</td>
                            <td>{b.phoneNumber}</td>
                        </tr>
                    ))
                }
            </tbody>
        </table>
        </>
    );
}

export default BowlerList;
