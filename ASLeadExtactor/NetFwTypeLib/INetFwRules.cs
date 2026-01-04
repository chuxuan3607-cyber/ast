using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace NetFwTypeLib
{
	[TypeIdentifier]
	[Guid("9C4C6277-5027-441E-AFAE-CA1F542DA009")]
	[CompilerGenerated]
	[ComImport]
	public interface INetFwRules : IEnumerable
	{
		void _VtblGap1_1();

		[DispId(2)]
		[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
		void Add([MarshalAs(UnmanagedType.Interface)] [In] INetFwRule rule);

		[DispId(3)]
		[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
		void Remove([MarshalAs(UnmanagedType.BStr)] [In] string Name);
	}
}
