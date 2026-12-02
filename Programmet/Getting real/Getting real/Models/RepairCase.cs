using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Getting_real
{
    public class RepairCase
    {
		//Automatic Case number
		private static int caseNumAuto = 1;

		//Repair case number
		private int repairNumber;
		public int RepairNumber
		{
			get { return repairNumber; }
			private set { repairNumber = value; }
		}

		//Description of defect on bicycle
		private string defectDesc;
		public string DefectDesc
		{
			get { return defectDesc; }
			set { defectDesc = value; }
		}

		//Description of defect header for bicycle
		private string defectHeader;

		public string DefectHeader { get; set; }

		//Status of repaircase
		private StatusEnum status;
		public StatusEnum Status { get; set; }

		//Start date of repaircase
		private DateTime startDate;
		public DateTime StartDate { get; set; }

		//End date of repaircase
		private DateTime endDate;
		public DateTime EndDate { get; set; }

		//Frame number of bicycle
		private int frameNumber;
		public int FrameNumber { get; set; }

		//Model of bicycle
		private string model;
		public string Model { get; set; }

		//Constructor runs when new RepairCase is created
		public RepairCase(string defectHeader, string model, int frameNumber, string defectDesc)
        {
			DefectDesc = defectDesc;
			DefectHeader = defectHeader;
			FrameNumber = frameNumber;
			Model = model;
			//repairNumber set to caseNumAuto  // caseNumAuto updated by +1 afterwards
            repairNumber = caseNumAuto;
            caseNumAuto += 1;
            // Status value set to Oprettet
            status = StatusEnum.Oprettet;
			//startDate for the RepairCase is set
			StartDate = DateTime.Now;
        }
    }
}
