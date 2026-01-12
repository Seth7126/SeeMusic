using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace Newtonsoft.Json.Serialization
{
	// Token: 0x020000CB RID: 203
	public class ErrorEventArgs : EventArgs
	{
		// Token: 0x0600091E RID: 2334 RVA: 0x00032A34 File Offset: 0x00030C34
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 889648, XrefRangeEnd = 889654, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ErrorEventArgs(Object currentObject, ErrorContext errorContext)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ErrorEventArgs>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(currentObject);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(errorContext);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ErrorEventArgs.NativeMethodInfoPtr__ctor_Public_Void_Object_ErrorContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600091F RID: 2335 RVA: 0x00032AB0 File Offset: 0x00030CB0
		// Note: this type is marked as 'beforefieldinit'.
		static ErrorEventArgs()
		{
			Il2CppClassPointerStore<ErrorEventArgs>.NativeClassPtr = IL2CPP.GetIl2CppClass("Newtonsoft.Json.dll", "Newtonsoft.Json.Serialization", "ErrorEventArgs");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ErrorEventArgs>.NativeClassPtr);
			ErrorEventArgs.NativeFieldInfoPtr_field_Private_Object_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ErrorEventArgs>.NativeClassPtr, "<CurrentObject>k__BackingField");
			ErrorEventArgs.NativeFieldInfoPtr_field_Private_ErrorContext_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ErrorEventArgs>.NativeClassPtr, "<ErrorContext>k__BackingField");
			ErrorEventArgs.NativeMethodInfoPtr__ctor_Public_Void_Object_ErrorContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ErrorEventArgs>.NativeClassPtr, 100664453);
		}

		// Token: 0x06000920 RID: 2336 RVA: 0x00032B1C File Offset: 0x00030D1C
		public ErrorEventArgs(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700025A RID: 602
		// (get) Token: 0x06000921 RID: 2337 RVA: 0x00032B28 File Offset: 0x00030D28
		// (set) Token: 0x06000922 RID: 2338 RVA: 0x00032B5C File Offset: 0x00030D5C
		public unsafe Object field_Private_Object_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ErrorEventArgs.NativeFieldInfoPtr_field_Private_Object_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ErrorEventArgs.NativeFieldInfoPtr_field_Private_Object_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700025B RID: 603
		// (get) Token: 0x06000923 RID: 2339 RVA: 0x00032B84 File Offset: 0x00030D84
		// (set) Token: 0x06000924 RID: 2340 RVA: 0x00032BB8 File Offset: 0x00030DB8
		public unsafe ErrorContext field_Private_ErrorContext_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ErrorEventArgs.NativeFieldInfoPtr_field_Private_ErrorContext_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ErrorContext>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ErrorEventArgs.NativeFieldInfoPtr_field_Private_ErrorContext_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400070A RID: 1802
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Object_0;

		// Token: 0x0400070B RID: 1803
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_ErrorContext_0;

		// Token: 0x0400070C RID: 1804
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_ErrorContext_0;
	}
}
