using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace Il2CppMicrosoft.CSharp.RuntimeBinder.Semantics
{
	// Token: 0x0200005B RID: 91
	public sealed class UdConvInfo : ValueType
	{
		// Token: 0x060004A2 RID: 1186 RVA: 0x0001F1DC File Offset: 0x0001D3DC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 970733, RefRangeEnd = 970734, XrefRangeStart = 970732, XrefRangeEnd = 970733, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe UdConvInfo(MethWithType mwt, bool srcImplicit, bool dstImplicit)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UdConvInfo>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(mwt);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref srcImplicit;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dstImplicit;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UdConvInfo.NativeMethodInfoPtr__ctor_Public_Void_MethWithType_Boolean_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004A3 RID: 1187 RVA: 0x0001F26C File Offset: 0x0001D46C
		// Note: this type is marked as 'beforefieldinit'.
		static UdConvInfo()
		{
			Il2CppClassPointerStore<UdConvInfo>.NativeClassPtr = IL2CPP.GetIl2CppClass("Microsoft.CSharp.dll", "Microsoft.CSharp.RuntimeBinder.Semantics", "UdConvInfo");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UdConvInfo>.NativeClassPtr);
			UdConvInfo.NativeFieldInfoPtr_Meth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UdConvInfo>.NativeClassPtr, "Meth");
			UdConvInfo.NativeFieldInfoPtr_SrcImplicit = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UdConvInfo>.NativeClassPtr, "SrcImplicit");
			UdConvInfo.NativeFieldInfoPtr_DstImplicit = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UdConvInfo>.NativeClassPtr, "DstImplicit");
			UdConvInfo.NativeMethodInfoPtr__ctor_Public_Void_MethWithType_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UdConvInfo>.NativeClassPtr, 100663990);
		}

		// Token: 0x060004A4 RID: 1188 RVA: 0x00002218 File Offset: 0x00000418
		public UdConvInfo(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x060004A5 RID: 1189 RVA: 0x0001F2EC File Offset: 0x0001D4EC
		public UdConvInfo()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UdConvInfo>.NativeClassPtr))
		{
		}

		// Token: 0x17000111 RID: 273
		// (get) Token: 0x060004A6 RID: 1190 RVA: 0x0001F300 File Offset: 0x0001D500
		// (set) Token: 0x060004A7 RID: 1191 RVA: 0x0001F334 File Offset: 0x0001D534
		public unsafe MethWithType Meth
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UdConvInfo.NativeFieldInfoPtr_Meth);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MethWithType>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UdConvInfo.NativeFieldInfoPtr_Meth), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000112 RID: 274
		// (get) Token: 0x060004A8 RID: 1192 RVA: 0x0001F35C File Offset: 0x0001D55C
		// (set) Token: 0x060004A9 RID: 1193 RVA: 0x0001F384 File Offset: 0x0001D584
		public unsafe bool SrcImplicit
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UdConvInfo.NativeFieldInfoPtr_SrcImplicit);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UdConvInfo.NativeFieldInfoPtr_SrcImplicit)) = value;
			}
		}

		// Token: 0x17000113 RID: 275
		// (get) Token: 0x060004AA RID: 1194 RVA: 0x0001F3A8 File Offset: 0x0001D5A8
		// (set) Token: 0x060004AB RID: 1195 RVA: 0x0001F3D0 File Offset: 0x0001D5D0
		public unsafe bool DstImplicit
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UdConvInfo.NativeFieldInfoPtr_DstImplicit);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UdConvInfo.NativeFieldInfoPtr_DstImplicit)) = value;
			}
		}

		// Token: 0x04000533 RID: 1331
		private static readonly IntPtr NativeFieldInfoPtr_Meth;

		// Token: 0x04000534 RID: 1332
		private static readonly IntPtr NativeFieldInfoPtr_SrcImplicit;

		// Token: 0x04000535 RID: 1333
		private static readonly IntPtr NativeFieldInfoPtr_DstImplicit;

		// Token: 0x04000536 RID: 1334
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_MethWithType_Boolean_Boolean_0;
	}
}
