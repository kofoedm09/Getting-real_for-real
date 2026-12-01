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

		public string DefectHeader
		{
			get { return defectHeader; }
			set { defectHeader = value; }
		}


		//Status of repaircase
		private StatusEnum status;
		public StatusEnum Status
		{
			get { return status; }
			set { status = value; }
		}

		//Start date of repaircase
		private DateTime startDate;
		public DateTime StartDate
		{
			get { return startDate; }
			private set { startDate = value; }
		}

		//End date of repaircase
		private DateTime endDate;
		public DateTime EndDate
		{
			get { return endDate; }
			set { endDate = value; }
		}

		//Frame number of bicycle
		private int frameNumber;

		public int FrameNumber
		{
			get { return frameNumber; }
			set { frameNumber = value; }
		}

		//Model of bicycle
		private string model;

		public string Model
		{
			get { return model; }
			set { model = value; }
		}



		//Constructor runs when new RepairCase is created
		public RepairCase(string defectDesc, string defectHeader, int frameNumber, string model)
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
			startDate = DateTime.Now;
        }
    }
}
