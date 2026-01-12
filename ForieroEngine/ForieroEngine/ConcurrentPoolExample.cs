using System;
using ForieroEngine.Pooling.Concurrent;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

// Token: 0x02000018 RID: 24
public class ConcurrentPoolExample : Object
{
	// Token: 0x0600016C RID: 364 RVA: 0x00007EC8 File Offset: 0x000060C8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1115184, XrefRangeEnd = 1115198, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void Example()
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConcurrentPoolExample.NativeMethodInfoPtr_Example_Public_Static_Void_0, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600016D RID: 365 RVA: 0x00007EFC File Offset: 0x000060FC
	[CallerCount(2066)]
	[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe ConcurrentPoolExample()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ConcurrentPoolExample>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConcurrentPoolExample.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600016E RID: 366 RVA: 0x00007F48 File Offset: 0x00006148
	// Note: this type is marked as 'beforefieldinit'.
	static ConcurrentPoolExample()
	{
		Il2CppClassPointerStore<ConcurrentPoolExample>.NativeClassPtr = IL2CPP.GetIl2CppClass("ForieroEngine.dll", "", "ConcurrentPoolExample");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ConcurrentPoolExample>.NativeClassPtr);
		ConcurrentPoolExample.NativeMethodInfoPtr_Example_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConcurrentPoolExample>.NativeClassPtr, 100663437);
		ConcurrentPoolExample.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConcurrentPoolExample>.NativeClassPtr, 100663438);
	}

	// Token: 0x0600016F RID: 367 RVA: 0x00004557 File Offset: 0x00002757
	public ConcurrentPoolExample(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x04000105 RID: 261
	private static readonly IntPtr NativeMethodInfoPtr_Example_Public_Static_Void_0;

	// Token: 0x04000106 RID: 262
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

	// Token: 0x02000019 RID: 25
	public class MyObject : RecyclableObject
	{
		// Token: 0x1700007B RID: 123
		// (get) Token: 0x06000170 RID: 368 RVA: 0x00007FA0 File Offset: 0x000061A0
		// (set) Token: 0x06000171 RID: 369 RVA: 0x00007FEC File Offset: 0x000061EC
		public unsafe string Name
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConcurrentPoolExample.MyObject.NativeMethodInfoPtr_get_Name_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 29455, RefRangeEnd = 29456, XrefRangeStart = 29455, XrefRangeEnd = 29456, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConcurrentPoolExample.MyObject.NativeMethodInfoPtr_set_Name_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000172 RID: 370 RVA: 0x00008048 File Offset: 0x00006248
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1115181, XrefRangeEnd = 1115184, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Recycle()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ConcurrentPoolExample.MyObject.NativeMethodInfoPtr_Recycle_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000173 RID: 371 RVA: 0x00008098 File Offset: 0x00006298
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MyObject()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ConcurrentPoolExample.MyObject>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConcurrentPoolExample.MyObject.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000174 RID: 372 RVA: 0x000080E4 File Offset: 0x000062E4
		// Note: this type is marked as 'beforefieldinit'.
		static MyObject()
		{
			Il2CppClassPointerStore<ConcurrentPoolExample.MyObject>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ConcurrentPoolExample>.NativeClassPtr, "MyObject");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ConcurrentPoolExample.MyObject>.NativeClassPtr);
			ConcurrentPoolExample.MyObject.NativeFieldInfoPtr_field_Private_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ConcurrentPoolExample.MyObject>.NativeClassPtr, "<Name>k__BackingField");
			ConcurrentPoolExample.MyObject.NativeMethodInfoPtr_get_Name_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConcurrentPoolExample.MyObject>.NativeClassPtr, 100663439);
			ConcurrentPoolExample.MyObject.NativeMethodInfoPtr_set_Name_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConcurrentPoolExample.MyObject>.NativeClassPtr, 100663440);
			ConcurrentPoolExample.MyObject.NativeMethodInfoPtr_Recycle_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConcurrentPoolExample.MyObject>.NativeClassPtr, 100663441);
			ConcurrentPoolExample.MyObject.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConcurrentPoolExample.MyObject>.NativeClassPtr, 100663442);
		}

		// Token: 0x06000175 RID: 373 RVA: 0x00008173 File Offset: 0x00006373
		public MyObject(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700007A RID: 122
		// (get) Token: 0x06000176 RID: 374 RVA: 0x0000817C File Offset: 0x0000637C
		// (set) Token: 0x06000177 RID: 375 RVA: 0x000081A5 File Offset: 0x000063A5
		public unsafe string field_Private_String_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConcurrentPoolExample.MyObject.NativeFieldInfoPtr_field_Private_String_0);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConcurrentPoolExample.MyObject.NativeFieldInfoPtr_field_Private_String_0), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x04000107 RID: 263
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_0;

		// Token: 0x04000108 RID: 264
		private static readonly IntPtr NativeMethodInfoPtr_get_Name_Public_get_String_0;

		// Token: 0x04000109 RID: 265
		private static readonly IntPtr NativeMethodInfoPtr_set_Name_Public_set_Void_String_0;

		// Token: 0x0400010A RID: 266
		private static readonly IntPtr NativeMethodInfoPtr_Recycle_Public_Virtual_Void_0;

		// Token: 0x0400010B RID: 267
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
