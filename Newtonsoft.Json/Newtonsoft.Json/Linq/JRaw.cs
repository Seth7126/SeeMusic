using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace Newtonsoft.Json.Linq
{
	// Token: 0x02000113 RID: 275
	public class JRaw : JValue
	{
		// Token: 0x06000DD8 RID: 3544 RVA: 0x0004E510 File Offset: 0x0004C710
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 895982, XrefRangeEnd = 895983, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe JRaw(JRaw other, JsonCloneSettings settings)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<JRaw>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(other);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(settings);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JRaw.NativeMethodInfoPtr__ctor_Internal_Void_JRaw_JsonCloneSettings_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000DD9 RID: 3545 RVA: 0x0004E58C File Offset: 0x0004C78C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 895988, RefRangeEnd = 895989, XrefRangeStart = 895983, XrefRangeEnd = 895988, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe JRaw(Object rawJson)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<JRaw>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(rawJson);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JRaw.NativeMethodInfoPtr__ctor_Public_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000DDA RID: 3546 RVA: 0x0004E5F0 File Offset: 0x0004C7F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 895989, XrefRangeEnd = 896020, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static JRaw Create(JsonReader reader)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JRaw.NativeMethodInfoPtr_Create_Public_Static_JRaw_JsonReader_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<JRaw>(intPtr3) : null;
			}
		}

		// Token: 0x06000DDB RID: 3547 RVA: 0x0004E650 File Offset: 0x0004C850
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 896020, XrefRangeEnd = 896024, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override JToken CloneToken(JsonCloneSettings settings)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(settings);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), JRaw.NativeMethodInfoPtr_CloneToken_Internal_Virtual_JToken_JsonCloneSettings_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<JToken>(intPtr3) : null;
			}
		}

		// Token: 0x06000DDC RID: 3548 RVA: 0x0004E6C8 File Offset: 0x0004C8C8
		// Note: this type is marked as 'beforefieldinit'.
		static JRaw()
		{
			Il2CppClassPointerStore<JRaw>.NativeClassPtr = IL2CPP.GetIl2CppClass("Newtonsoft.Json.dll", "Newtonsoft.Json.Linq", "JRaw");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<JRaw>.NativeClassPtr);
			JRaw.NativeMethodInfoPtr__ctor_Internal_Void_JRaw_JsonCloneSettings_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JRaw>.NativeClassPtr, 100665155);
			JRaw.NativeMethodInfoPtr__ctor_Public_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JRaw>.NativeClassPtr, 100665156);
			JRaw.NativeMethodInfoPtr_Create_Public_Static_JRaw_JsonReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JRaw>.NativeClassPtr, 100665157);
			JRaw.NativeMethodInfoPtr_CloneToken_Internal_Virtual_JToken_JsonCloneSettings_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JRaw>.NativeClassPtr, 100665158);
		}

		// Token: 0x06000DDD RID: 3549 RVA: 0x0004E748 File Offset: 0x0004C948
		public JRaw(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000A95 RID: 2709
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_JRaw_JsonCloneSettings_0;

		// Token: 0x04000A96 RID: 2710
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_0;

		// Token: 0x04000A97 RID: 2711
		private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Static_JRaw_JsonReader_0;

		// Token: 0x04000A98 RID: 2712
		private static readonly IntPtr NativeMethodInfoPtr_CloneToken_Internal_Virtual_JToken_JsonCloneSettings_0;
	}
}
