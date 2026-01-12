using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace Il2CppMono.Globalization.Unicode
{
	// Token: 0x02000054 RID: 84
	public class ContractionComparer : Object
	{
		// Token: 0x060001C3 RID: 451 RVA: 0x0000BCAC File Offset: 0x00009EAC
		[CallerCount(0)]
		public unsafe virtual int Compare(Contraction c1, Contraction c2)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(c1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(c2);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ContractionComparer.NativeMethodInfoPtr_Compare_Public_Virtual_Final_New_Int32_Contraction_Contraction_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060001C4 RID: 452 RVA: 0x0000BD2C File Offset: 0x00009F2C
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ContractionComparer()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ContractionComparer>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ContractionComparer.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001C5 RID: 453 RVA: 0x0000BD78 File Offset: 0x00009F78
		// Note: this type is marked as 'beforefieldinit'.
		static ContractionComparer()
		{
			Il2CppClassPointerStore<ContractionComparer>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "Mono.Globalization.Unicode", "ContractionComparer");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ContractionComparer>.NativeClassPtr);
			ContractionComparer.NativeFieldInfoPtr_Instance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ContractionComparer>.NativeClassPtr, "Instance");
			ContractionComparer.NativeMethodInfoPtr_Compare_Public_Virtual_Final_New_Int32_Contraction_Contraction_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContractionComparer>.NativeClassPtr, 100663501);
			ContractionComparer.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContractionComparer>.NativeClassPtr, 100663502);
		}

		// Token: 0x060001C6 RID: 454 RVA: 0x0000215C File Offset: 0x0000035C
		public ContractionComparer(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x060001C7 RID: 455 RVA: 0x0000BDE4 File Offset: 0x00009FE4
		// (set) Token: 0x060001C8 RID: 456 RVA: 0x0000BE0F File Offset: 0x0000A00F
		public unsafe static ContractionComparer Instance
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ContractionComparer.NativeFieldInfoPtr_Instance, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ContractionComparer>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ContractionComparer.NativeFieldInfoPtr_Instance, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040002A5 RID: 677
		private static readonly IntPtr NativeFieldInfoPtr_Instance;

		// Token: 0x040002A6 RID: 678
		private static readonly IntPtr NativeMethodInfoPtr_Compare_Public_Virtual_Final_New_Int32_Contraction_Contraction_0;

		// Token: 0x040002A7 RID: 679
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
