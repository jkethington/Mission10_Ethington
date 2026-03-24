import { useEffect, useState } from "react";
import type { bowler } from "./types/Bowler";

function BowlerList() {
    const [bowlers, setBowlers] = useState<bowler[]>([]);

    useEffect(() => {
        const fetchBowlers = async () => {
            try {
                const response = await fetch("https://localhost:5000/api/Bowling");
                const data: bowler[] = await response.json();
                setBowlers(data);
            } catch (error) {
                console.error("Error fetching bowlers", error);
            }
        };

        fetchBowlers();
    }, []);

    return (
        <table>
            <thead>
                <tr>
                    <th>First Name</th>
                    <th>Middle Initial</th>
                    <th>Last Name</th>
                    <th>Team Name</th>
                    <th>Address</th>
                    <th>City</th>
                    <th>State</th>
                    <th>Zip</th>
                    <th>Phone Number</th>
                </tr>
            </thead>
            <tbody>
                {bowlers.map((bowler) => (
                    <tr key={bowler.bowlerID}>
                        <td>{bowler.bowlerFirstName}</td>
                        <td>{bowler.bowlerMiddleInit}</td>
                        <td>{bowler.bowlerLastName}</td>
                        <td>{bowler.teamName}</td>
                        <td>{bowler.bowlerAddress}</td>
                        <td>{bowler.bowlerCity}</td>
                        <td>{bowler.bowlerState}</td>
                        <td>{bowler.bowlerZip}</td>
                        <td>{bowler.bowlerPhoneNumber}</td>
                    </tr>
                ))}
            </tbody>
        </table>
    );
}

export default BowlerList;