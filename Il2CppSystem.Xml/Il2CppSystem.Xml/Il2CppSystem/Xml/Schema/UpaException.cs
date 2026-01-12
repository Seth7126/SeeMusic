using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Xml.Schema
{
	// Token: 0x02000160 RID: 352
	public class UpaException : Exception
	{
		// Token: 0x06001BC8 RID: 7112 RVA: 0x000999F8 File Offset: 0x00097BF8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 523636, XrefRangeEnd = 523642, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe UpaException(Object particle1, Object particle2)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UpaException>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(particle1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(particle2);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UpaException.NativeMethodInfoPtr__ctor_Public_Void_Object_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170008FF RID: 2303
		// (get) Token: 0x06001BC9 RID: 7113 RVA: 0x00099A74 File Offset: 0x00097C74
		public unsafe Object Particle1
		{
			[CallerCount(6)]
			[CachedScanResults(RefRangeStart = 365693, RefRangeEnd = 365699, XrefRangeStart = 365693, XrefRangeEnd = 365699, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UpaException.NativeMethodInfoPtr_get_Particle1_Public_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x17000900 RID: 2304
		// (get) Token: 0x06001BCA RID: 7114 RVA: 0x00099ACC File Offset: 0x00097CCC
		public unsafe Object Particle2
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UpaException.NativeMethodInfoPtr_get_Particle2_Public_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x06001BCB RID: 7115 RVA: 0x00099B24 File Offset: 0x00097D24
		// Note: this type is marked as 'beforefieldinit'.
		static UpaException()
		{
			Il2CppClassPointerStore<UpaException>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml.Schema", "UpaException");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UpaException>.NativeClassPtr);
			UpaException.NativeFieldInfoPtr_particle1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UpaException>.NativeClassPtr, "particle1");
			UpaException.NativeFieldInfoPtr_particle2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UpaException>.NativeClassPtr, "particle2");
			UpaException.NativeMethodInfoPtr__ctor_Public_Void_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UpaException>.NativeClassPtr, 100667160);
			UpaException.NativeMethodInfoPtr_get_Particle1_Public_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UpaException>.NativeClassPtr, 100667161);
			UpaException.NativeMethodInfoPtr_get_Particle2_Public_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UpaException>.NativeClassPtr, 100667162);
		}

		// Token: 0x06001BCC RID: 7116 RVA: 0x00099BB8 File Offset: 0x00097DB8
		public UpaException(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170008FD RID: 2301
		// (get) Token: 0x06001BCD RID: 7117 RVA: 0x00099BC4 File Offset: 0x00097DC4
		// (set) Token: 0x06001BCE RID: 7118 RVA: 0x00099BF8 File Offset: 0x00097DF8
		public unsafe Object particle1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UpaException.NativeFieldInfoPtr_particle1);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UpaException.NativeFieldInfoPtr_particle1), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170008FE RID: 2302
		// (get) Token: 0x06001BCF RID: 7119 RVA: 0x00099C20 File Offset: 0x00097E20
		// (set) Token: 0x06001BD0 RID: 7120 RVA: 0x00099C54 File Offset: 0x00097E54
		public unsafe Object particle2
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UpaException.NativeFieldInfoPtr_particle2);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UpaException.NativeFieldInfoPtr_particle2), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04001663 RID: 5731
		private static readonly IntPtr NativeFieldInfoPtr_particle1;

		// Token: 0x04001664 RID: 5732
		private static readonly IntPtr NativeFieldInfoPtr_particle2;

		// Token: 0x04001665 RID: 5733
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_Object_0;

		// Token: 0x04001666 RID: 5734
		private static readonly IntPtr NativeMethodInfoPtr_get_Particle1_Public_get_Object_0;

		// Token: 0x04001667 RID: 5735
		private static readonly IntPtr NativeMethodInfoPtr_get_Particle2_Public_get_Object_0;
	}
}
