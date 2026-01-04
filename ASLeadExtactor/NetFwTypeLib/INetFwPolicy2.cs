using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace NetFwTypeLib
{
	[CompilerGenerated]
	[TypeIdentifier]
	[Guid("98325047-C671-4174-8D81-DEFCD3F03186")]
	[ComImport]
	public interface INetFwPolicy2
	{
		void _VtblGap1_11();

		[DispId(7)]
		INetFwRules Rules
		{
			[DispId(7)]
			[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}
	}
}
