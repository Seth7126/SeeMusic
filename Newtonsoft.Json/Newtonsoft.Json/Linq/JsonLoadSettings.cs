using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace Newtonsoft.Json.Linq
{
	// Token: 0x02000115 RID: 277
	public class JsonLoadSettings : Object
	{
		// Token: 0x170003B4 RID: 948
		// (get) Token: 0x06000DE7 RID: 3559 RVA: 0x0004E964 File Offset: 0x0004CB64
		public unsafe CommentHandling CommentHandling
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonLoadSettings.NativeMethodInfoPtr_get_CommentHandling_Public_get_CommentHandling_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170003B5 RID: 949
		// (get) Token: 0x06000DE8 RID: 3560 RVA: 0x0004E9B4 File Offset: 0x0004CBB4
		public unsafe LineInfoHandling LineInfoHandling
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonLoadSettings.NativeMethodInfoPtr_get_LineInfoHandling_Public_get_LineInfoHandling_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170003B6 RID: 950
		// (get) Token: 0x06000DE9 RID: 3561 RVA: 0x0004EA04 File Offset: 0x0004CC04
		public unsafe DuplicatePropertyNameHandling DuplicatePropertyNameHandling
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonLoadSettings.NativeMethodInfoPtr_get_DuplicatePropertyNameHandling_Public_get_DuplicatePropertyNameHandling_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000DEA RID: 3562 RVA: 0x0004EA54 File Offset: 0x0004CC54
		// Note: this type is marked as 'beforefieldinit'.
		static JsonLoadSettings()
		{
			Il2CppClassPointerStore<JsonLoadSettings>.NativeClassPtr = IL2CPP.GetIl2CppClass("Newtonsoft.Json.dll", "Newtonsoft.Json.Linq", "JsonLoadSettings");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<JsonLoadSettings>.NativeClassPtr);
			JsonLoadSettings.NativeFieldInfoPtr__commentHandling = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonLoadSettings>.NativeClassPtr, "_commentHandling");
			JsonLoadSettings.NativeFieldInfoPtr__lineInfoHandling = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonLoadSettings>.NativeClassPtr, "_lineInfoHandling");
			JsonLoadSettings.NativeFieldInfoPtr__duplicatePropertyNameHandling = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonLoadSettings>.NativeClassPtr, "_duplicatePropertyNameHandling");
			JsonLoadSettings.NativeMethodInfoPtr_get_CommentHandling_Public_get_CommentHandling_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonLoadSettings>.NativeClassPtr, 100665163);
			JsonLoadSettings.NativeMethodInfoPtr_get_LineInfoHandling_Public_get_LineInfoHandling_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonLoadSettings>.NativeClassPtr, 100665164);
			JsonLoadSettings.NativeMethodInfoPtr_get_DuplicatePropertyNameHandling_Public_get_DuplicatePropertyNameHandling_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonLoadSettings>.NativeClassPtr, 100665165);
		}

		// Token: 0x06000DEB RID: 3563 RVA: 0x00002B3B File Offset: 0x00000D3B
		public JsonLoadSettings(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170003B1 RID: 945
		// (get) Token: 0x06000DEC RID: 3564 RVA: 0x0004EAFC File Offset: 0x0004CCFC
		// (set) Token: 0x06000DED RID: 3565 RVA: 0x0004EB24 File Offset: 0x0004CD24
		public unsafe CommentHandling _commentHandling
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonLoadSettings.NativeFieldInfoPtr__commentHandling);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonLoadSettings.NativeFieldInfoPtr__commentHandling)) = value;
			}
		}

		// Token: 0x170003B2 RID: 946
		// (get) Token: 0x06000DEE RID: 3566 RVA: 0x0004EB48 File Offset: 0x0004CD48
		// (set) Token: 0x06000DEF RID: 3567 RVA: 0x0004EB70 File Offset: 0x0004CD70
		public unsafe LineInfoHandling _lineInfoHandling
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonLoadSettings.NativeFieldInfoPtr__lineInfoHandling);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonLoadSettings.NativeFieldInfoPtr__lineInfoHandling)) = value;
			}
		}

		// Token: 0x170003B3 RID: 947
		// (get) Token: 0x06000DF0 RID: 3568 RVA: 0x0004EB94 File Offset: 0x0004CD94
		// (set) Token: 0x06000DF1 RID: 3569 RVA: 0x0004EBBC File Offset: 0x0004CDBC
		public unsafe DuplicatePropertyNameHandling _duplicatePropertyNameHandling
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonLoadSettings.NativeFieldInfoPtr__duplicatePropertyNameHandling);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonLoadSettings.NativeFieldInfoPtr__duplicatePropertyNameHandling)) = value;
			}
		}

		// Token: 0x04000A9E RID: 2718
		private static readonly IntPtr NativeFieldInfoPtr__commentHandling;

		// Token: 0x04000A9F RID: 2719
		private static readonly IntPtr NativeFieldInfoPtr__lineInfoHandling;

		// Token: 0x04000AA0 RID: 2720
		private static readonly IntPtr NativeFieldInfoPtr__duplicatePropertyNameHandling;

		// Token: 0x04000AA1 RID: 2721
		private static readonly IntPtr NativeMethodInfoPtr_get_CommentHandling_Public_get_CommentHandling_0;

		// Token: 0x04000AA2 RID: 2722
		private static readonly IntPtr NativeMethodInfoPtr_get_LineInfoHandling_Public_get_LineInfoHandling_0;

		// Token: 0x04000AA3 RID: 2723
		private static readonly IntPtr NativeMethodInfoPtr_get_DuplicatePropertyNameHandling_Public_get_DuplicatePropertyNameHandling_0;
	}
}
