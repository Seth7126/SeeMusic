using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;

namespace Newtonsoft.Json.Bson
{
	// Token: 0x0200014C RID: 332
	public class BsonObject : BsonToken
	{
		// Token: 0x060010F7 RID: 4343 RVA: 0x00060AFC File Offset: 0x0005ECFC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 901423, XrefRangeEnd = 901439, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Add(string name, BsonToken token)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(token);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BsonObject.NativeMethodInfoPtr_Add_Public_Void_String_BsonToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000484 RID: 1156
		// (get) Token: 0x060010F8 RID: 4344 RVA: 0x00060B70 File Offset: 0x0005ED70
		public unsafe override BsonType Type
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BsonObject.NativeMethodInfoPtr_get_Type_Public_Virtual_get_BsonType_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060010F9 RID: 4345 RVA: 0x00060BCC File Offset: 0x0005EDCC
		// Note: this type is marked as 'beforefieldinit'.
		static BsonObject()
		{
			Il2CppClassPointerStore<BsonObject>.NativeClassPtr = IL2CPP.GetIl2CppClass("Newtonsoft.Json.dll", "Newtonsoft.Json.Bson", "BsonObject");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BsonObject>.NativeClassPtr);
			BsonObject.NativeFieldInfoPtr__children = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BsonObject>.NativeClassPtr, "_children");
			BsonObject.NativeMethodInfoPtr_Add_Public_Void_String_BsonToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BsonObject>.NativeClassPtr, 100665666);
			BsonObject.NativeMethodInfoPtr_get_Type_Public_Virtual_get_BsonType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BsonObject>.NativeClassPtr, 100665667);
		}

		// Token: 0x060010FA RID: 4346 RVA: 0x00060C38 File Offset: 0x0005EE38
		public BsonObject(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000483 RID: 1155
		// (get) Token: 0x060010FB RID: 4347 RVA: 0x00060C44 File Offset: 0x0005EE44
		// (set) Token: 0x060010FC RID: 4348 RVA: 0x00060C78 File Offset: 0x0005EE78
		public unsafe List<BsonProperty> _children
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BsonObject.NativeFieldInfoPtr__children);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<BsonProperty>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BsonObject.NativeFieldInfoPtr__children), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000D03 RID: 3331
		private static readonly IntPtr NativeFieldInfoPtr__children;

		// Token: 0x04000D04 RID: 3332
		private static readonly IntPtr NativeMethodInfoPtr_Add_Public_Void_String_BsonToken_0;

		// Token: 0x04000D05 RID: 3333
		private static readonly IntPtr NativeMethodInfoPtr_get_Type_Public_Virtual_get_BsonType_0;
	}
}
