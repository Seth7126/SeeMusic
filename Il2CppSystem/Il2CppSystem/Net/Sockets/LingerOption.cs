using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Net.Sockets
{
	// Token: 0x02000259 RID: 601
	public class LingerOption : Object
	{
		// Token: 0x060024C6 RID: 9414 RVA: 0x000B8054 File Offset: 0x000B6254
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 604832, XrefRangeEnd = 604833, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe LingerOption(bool enable, int seconds)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LingerOption>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref enable;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref seconds;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LingerOption.NativeMethodInfoPtr__ctor_Public_Void_Boolean_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000B99 RID: 2969
		// (set) Token: 0x060024C7 RID: 9415 RVA: 0x000B80C4 File Offset: 0x000B62C4
		public unsafe bool Enabled
		{
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LingerOption.NativeMethodInfoPtr_set_Enabled_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000B9A RID: 2970
		// (set) Token: 0x060024C8 RID: 9416 RVA: 0x000B8118 File Offset: 0x000B6318
		public unsafe int LingerTime
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 442484, RefRangeEnd = 442492, XrefRangeStart = 442484, XrefRangeEnd = 442492, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LingerOption.NativeMethodInfoPtr_set_LingerTime_Public_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060024C9 RID: 9417 RVA: 0x000B816C File Offset: 0x000B636C
		// Note: this type is marked as 'beforefieldinit'.
		static LingerOption()
		{
			Il2CppClassPointerStore<LingerOption>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Net.Sockets", "LingerOption");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LingerOption>.NativeClassPtr);
			LingerOption.NativeFieldInfoPtr_enabled = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LingerOption>.NativeClassPtr, "enabled");
			LingerOption.NativeFieldInfoPtr_lingerTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LingerOption>.NativeClassPtr, "lingerTime");
			LingerOption.NativeMethodInfoPtr__ctor_Public_Void_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LingerOption>.NativeClassPtr, 100667678);
			LingerOption.NativeMethodInfoPtr_set_Enabled_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LingerOption>.NativeClassPtr, 100667679);
			LingerOption.NativeMethodInfoPtr_set_LingerTime_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LingerOption>.NativeClassPtr, 100667680);
		}

		// Token: 0x060024CA RID: 9418 RVA: 0x0000257C File Offset: 0x0000077C
		public LingerOption(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000B97 RID: 2967
		// (get) Token: 0x060024CB RID: 9419 RVA: 0x000B8200 File Offset: 0x000B6400
		// (set) Token: 0x060024CC RID: 9420 RVA: 0x000B8228 File Offset: 0x000B6428
		public unsafe bool enabled
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LingerOption.NativeFieldInfoPtr_enabled);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LingerOption.NativeFieldInfoPtr_enabled)) = value;
			}
		}

		// Token: 0x17000B98 RID: 2968
		// (get) Token: 0x060024CD RID: 9421 RVA: 0x000B824C File Offset: 0x000B644C
		// (set) Token: 0x060024CE RID: 9422 RVA: 0x000B8274 File Offset: 0x000B6474
		public unsafe int lingerTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LingerOption.NativeFieldInfoPtr_lingerTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LingerOption.NativeFieldInfoPtr_lingerTime)) = value;
			}
		}

		// Token: 0x04001CDE RID: 7390
		private static readonly IntPtr NativeFieldInfoPtr_enabled;

		// Token: 0x04001CDF RID: 7391
		private static readonly IntPtr NativeFieldInfoPtr_lingerTime;

		// Token: 0x04001CE0 RID: 7392
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Boolean_Int32_0;

		// Token: 0x04001CE1 RID: 7393
		private static readonly IntPtr NativeMethodInfoPtr_set_Enabled_Public_set_Void_Boolean_0;

		// Token: 0x04001CE2 RID: 7394
		private static readonly IntPtr NativeMethodInfoPtr_set_LingerTime_Public_set_Void_Int32_0;
	}
}
