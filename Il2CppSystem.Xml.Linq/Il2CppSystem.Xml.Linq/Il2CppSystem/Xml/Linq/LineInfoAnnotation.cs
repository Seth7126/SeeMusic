using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Xml.Linq
{
	// Token: 0x02000004 RID: 4
	public class LineInfoAnnotation : Object
	{
		// Token: 0x0600000A RID: 10 RVA: 0x000022B0 File Offset: 0x000004B0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 649569, RefRangeEnd = 649570, XrefRangeStart = 649569, XrefRangeEnd = 649570, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe LineInfoAnnotation(int lineNumber, int linePosition)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LineInfoAnnotation>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref lineNumber;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref linePosition;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LineInfoAnnotation.NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600000B RID: 11 RVA: 0x00002320 File Offset: 0x00000520
		// Note: this type is marked as 'beforefieldinit'.
		static LineInfoAnnotation()
		{
			Il2CppClassPointerStore<LineInfoAnnotation>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.Linq.dll", "System.Xml.Linq", "LineInfoAnnotation");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LineInfoAnnotation>.NativeClassPtr);
			LineInfoAnnotation.NativeFieldInfoPtr_lineNumber = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LineInfoAnnotation>.NativeClassPtr, "lineNumber");
			LineInfoAnnotation.NativeFieldInfoPtr_linePosition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LineInfoAnnotation>.NativeClassPtr, "linePosition");
			LineInfoAnnotation.NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LineInfoAnnotation>.NativeClassPtr, 100663300);
		}

		// Token: 0x0600000C RID: 12 RVA: 0x00002198 File Offset: 0x00000398
		public LineInfoAnnotation(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x0600000D RID: 13 RVA: 0x0000238C File Offset: 0x0000058C
		// (set) Token: 0x0600000E RID: 14 RVA: 0x000023B4 File Offset: 0x000005B4
		public unsafe int lineNumber
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LineInfoAnnotation.NativeFieldInfoPtr_lineNumber);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LineInfoAnnotation.NativeFieldInfoPtr_lineNumber)) = value;
			}
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x0600000F RID: 15 RVA: 0x000023D8 File Offset: 0x000005D8
		// (set) Token: 0x06000010 RID: 16 RVA: 0x00002400 File Offset: 0x00000600
		public unsafe int linePosition
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LineInfoAnnotation.NativeFieldInfoPtr_linePosition);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LineInfoAnnotation.NativeFieldInfoPtr_linePosition)) = value;
			}
		}

		// Token: 0x04000005 RID: 5
		private static readonly IntPtr NativeFieldInfoPtr_lineNumber;

		// Token: 0x04000006 RID: 6
		private static readonly IntPtr NativeFieldInfoPtr_linePosition;

		// Token: 0x04000007 RID: 7
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_0;
	}
}
