using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace LinkProcessorLeadLib
{
	[TypeIdentifier]
	[CompilerGenerated]
	[Guid("A2621AFB-5993-450F-8321-979FA2CB5236")]
	[ComImport]
	public interface ICrawler
	{
		[DispId(1)]
		[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
		int IsInternetAvailable();

		void _VtblGap1_1();

		[DispId(3)]
		[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
		int Initialize([In] int parent, [MarshalAs(UnmanagedType.BStr)] [In] string strI);

		[DispId(4)]
		[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
		int CheckGridVals();

		[DispId(5)]
		[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
		int Activate();

		[DispId(6)]
		[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string GetWorkerProc();

		[DispId(7)]
		[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
		void setConnection([In] int cnc);

		[DispId(8)]
		[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
		int GetConnection();

		[DispId(9)]
		int GetnConnVal
		{
			[DispId(9)]
			[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
			get;
		}

		[DispId(10)]
		int GetConnVal
		{
			[DispId(10)]
			[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
			get;
		}

		[DispId(11)]
		int nxyz232
		{
			[DispId(11)]
			[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
			get;
		}

		[DispId(12)]
		string GetImportInfo
		{
			[DispId(12)]
			[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
			[return: MarshalAs(UnmanagedType.BStr)]
			get;
		}

		[DispId(13)]
		int GridPrinting
		{
			[DispId(13)]
			[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
			get;
		}

		void _VtblGap2_1();

		[DispId(15)]
		int GridPropertyB
		{
			[DispId(15)]
			[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
			get;
		}

		void _VtblGap3_1();

		[DispId(17)]
		int GridProptery
		{
			[DispId(17)]
			[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
			set;
		}

		void _VtblGap4_1();

		[DispId(19)]
		string LoadStats
		{
			[DispId(19)]
			[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
			[return: MarshalAs(UnmanagedType.BStr)]
			get;
		}

		[DispId(20)]
		string UpdateApp
		{
			[DispId(20)]
			[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
			[param: MarshalAs(UnmanagedType.BStr)]
			[param: In]
			set;
		}

		[DispId(21)]
		int isNetActive
		{
			[DispId(21)]
			[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
			get;
		}

		[DispId(22)]
		string xAllDone
		{
			[DispId(22)]
			[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
			[return: MarshalAs(UnmanagedType.BStr)]
			get;
		}

		[DispId(23)]
		int VerXYZ
		{
			[DispId(23)]
			[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
			set;
		}

		[DispId(24)]
		int VerWXYZ
		{
			[DispId(24)]
			[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
			get;
		}

		[DispId(25)]
		int WLV
		{
			[DispId(25)]
			[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
			set;
		}

		[DispId(26)]
		string SDYVer
		{
			[DispId(26)]
			[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
			[param: MarshalAs(UnmanagedType.BStr)]
			[param: In]
			set;
		}

		[DispId(27)]
		short VerInter
		{
			[DispId(27)]
			[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
			set;
		}

		[DispId(28)]
		[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
		void EnhanceRegisteration(short RemainingDays);

		[DispId(29)]
		string verXyZDt
		{
			[DispId(29)]
			[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
			[return: MarshalAs(UnmanagedType.BStr)]
			get;
		}

		void _VtblGap5_1();

		[DispId(31)]
		[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
		int WriteConfig([MarshalAs(UnmanagedType.BStr)] [In] string section, [MarshalAs(UnmanagedType.BStr)] [In] string lpName, [MarshalAs(UnmanagedType.BStr)] [In] string lpVal, [MarshalAs(UnmanagedType.BStr)] [In] string lpPath);

		[DispId(32)]
		[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string ReadConfig([MarshalAs(UnmanagedType.BStr)] [In] string section, [MarshalAs(UnmanagedType.BStr)] [In] string lpName, [MarshalAs(UnmanagedType.BStr)] [In] string lpDefault, [In] int len, [MarshalAs(UnmanagedType.BStr)] [In] string lpPath);

		void _VtblGap6_3();

		[DispId(39)]
		string SetRKApp
		{
			[DispId(39)]
			[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
			[param: MarshalAs(UnmanagedType.BStr)]
			[param: In]
			set;
		}

		[DispId(40)]
		string verdpth
		{
			[DispId(40)]
			[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
			[param: MarshalAs(UnmanagedType.BStr)]
			[param: In]
			set;
		}
	}
}
